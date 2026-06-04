using CreditoAmbar.Application.DTOs.Common;
using CreditoAmbar.Application.DTOs.Creditos;
using CreditoAmbar.Application.DTOs.Pagos;
using CreditoAmbar.Application.Interfaces;
using CreditoAmbar.Domain.Entities;
using CreditoAmbar.Domain.Enums;
using CreditoAmbar.Domain.Interfaces;

namespace CreditoAmbar.Application.Services;

public class CreditoAppService(
    IUnitOfWork uow,
    ICreditoService creditoService) : ICreditoAppService
{
    public async Task<PagedResponse<CreditoResumenDto>> ObtenerTodosAsync(
        PaginacionDto paginacion, CancellationToken ct = default)
    {
        var todos = await uow.Creditos.GetAllAsync(ct);
        var total = todos.Count();
        var pagina = paginacion.Pagina <= 0 ? 1 : paginacion.Pagina;
        var tamano = paginacion.TamanoPagina <= 0 ? 20 : paginacion.TamanoPagina;

        var items = todos
            .Where(c => c.Estado != EstadoCredito.Liquidado &&
                        c.Estado != EstadoCredito.Cancelado)
            .Skip((pagina - 1) * tamano)
            .Take(tamano)
            .Select(c => new CreditoResumenDto(
                c.Id,
                c.ClienteId,
                c.Cliente?.Nombre + " " + c.Cliente?.ApellidoPaterno ?? "N/A",
                c.Cliente?.TelefonoCelular ?? "",
                c.MontoOtorgado,
                c.MontoSemanal,
                c.Estado.ToString(),
                c.ClienteCumplido,
                c.SemanaActual,
                c.TotalSemanas,
                creditoService.PuedeRenovar(c),
                c.FechaFinEstimada.ToString("yyyy-MM-dd")))
            .ToList();

        return new PagedResponse<CreditoResumenDto>(
            true, "OK", items, total, pagina, tamano,
            (int)Math.Ceiling(total / (double)tamano));
    }

    public async Task<CreditoResponseDto?> ObtenerPorIdAsync(
        Guid id, CancellationToken ct = default)
    {
        var credito = await uow.Creditos.GetByIdAsync(id, ct);
        if (credito is null) return null;

        var pagos = await uow.PagosProgramados
            .FindAsync(p => p.CreditoId == id, ct);

        return MapToDto(credito, pagos.ToList());
    }

    public async Task<CreditoResponseDto> CrearDesdeAprobacionAsync(
        Guid solicitudId, Guid empleadoId, CancellationToken ct = default)
    {
        var solicitud = await uow.Solicitudes.GetByIdAsync(solicitudId, ct)
            ?? throw new KeyNotFoundException("Solicitud no encontrada.");

        if (solicitud.Estado != EstadoSolicitud.Aprobada &&
            solicitud.Estado != EstadoSolicitud.AprobadaMontoMenor)
            throw new InvalidOperationException("La solicitud no está aprobada.");

        var monto = solicitud.MontoAprobado!.Value;
        var semanas = solicitud.PlazoSemanas;
        var montoSemanal = Math.Round(monto / semanas, 2);
        var fechaInicio = DateOnly.FromDateTime(DateTime.Today);

        var credito = new Credito
        {
            SolicitudId = solicitudId,
            ClienteId = solicitud.ClienteId,
            EmpleadoId = empleadoId,
            MontoOtorgado = monto,
            TotalSemanas = semanas,
            MontoSemanal = montoSemanal,
            MultaPorCadaMil = 50m,
            HoraLimitePago = new TimeOnly(5, 30),
            FechaInicio = fechaInicio,
            FechaFinEstimada = fechaInicio.AddDays(semanas * 7),
            Estado = EstadoCredito.Activo,
            ClienteCumplido = true
        };

        await uow.Creditos.AddAsync(credito, ct);
        await uow.SaveChangesAsync(ct);

        // Vincular garantía
        await uow.CreditoGarantias.AddAsync(new CreditoGarantia
        {
            CreditoId = credito.Id,
            GarantiaId = solicitud.GarantiaId,
            Estado = EstadoGarantia.EnCredito
        }, ct);

        // Actualizar estado de la garantía
        var garantia = await uow.Garantias.GetByIdAsync(solicitud.GarantiaId, ct);
        if (garantia is not null)
        {
            garantia.Estado = EstadoGarantia.EnCredito;
            await uow.Garantias.UpdateAsync(garantia, ct);
        }

        // Actualizar total de créditos del cliente
        var cliente = await uow.Clientes.GetByIdAsync(solicitud.ClienteId, ct);
        if (cliente is not null)
        {
            cliente.TotalCreditos++;
            await uow.Clientes.UpdateAsync(cliente, ct);
        }

        await uow.SaveChangesAsync(ct);

        // Generar calendario de pagos
        await creditoService.GenerarCalendarioPagosAsync(credito.Id, ct);

        // Registrar en historial
        await uow.HistorialEstados.AddAsync(new HistorialEstadoCredito
        {
            CreditoId = credito.Id,
            EstadoNuevo = EstadoCredito.Activo,
            Motivo = "Crédito creado desde solicitud aprobada.",
            EmpleadoId = empleadoId
        }, ct);

        await uow.SaveChangesAsync(ct);

        var pagos = await uow.PagosProgramados
            .FindAsync(p => p.CreditoId == credito.Id, ct);

        return MapToDto(credito, pagos.ToList());
    }

    public async Task<PagoRealizadoResponseDto> RegistrarPagoAsync(
        RegistrarPagoDto dto, Guid empleadoId, CancellationToken ct = default)
    {
        // Idempotencia
        var existentes = await uow.PagosRealizados
            .FindAsync(p => p.IdempotencyKey == dto.IdempotencyKey, ct);
        if (existentes.Any())
        {
            var existente = existentes.First();
            return new PagoRealizadoResponseDto(
                existente.Id,
                existente.MontoPagado,
                existente.FechaHoraPago.ToString("yyyy-MM-dd HH:mm"),
                existente.PagoTardio,
                existente.MultaCobrada,
                existente.MetodoPago.ToString(),
                existente.Observaciones);
        }

        var pagoProgramado = await uow.PagosProgramados.GetByIdAsync(
            dto.PagoProgramadoId, ct)
            ?? throw new KeyNotFoundException("Pago programado no encontrado.");

        if (pagoProgramado.Estado == EstadoPago.Pagado ||
            pagoProgramado.Estado == EstadoPago.PagadoConMulta)
            throw new InvalidOperationException("Este pago ya fue registrado.");

        var credito = await uow.Creditos.GetByIdAsync(pagoProgramado.CreditoId, ct)
            ?? throw new KeyNotFoundException("Crédito no encontrado.");

        var ahora = DateTime.UtcNow;
        var esTardio = creditoService.EsPagoTardio(pagoProgramado.FechaLimite, ahora);
        var multa = esTardio ? creditoService.CalcularMulta(credito.MontoOtorgado) : 0m;

        var pagoRealizado = new PagoRealizado
        {
            PagoProgramadoId = dto.PagoProgramadoId,
            EmpleadoId = empleadoId,
            MontoPagado = dto.MontoPagado,
            FechaHoraPago = ahora,
            PagoTardio = esTardio,
            MultaCobrada = multa,
            MetodoPago = Enum.Parse<MetodoPago>(dto.MetodoPago, true),
            Observaciones = dto.Observaciones,
            IdempotencyKey = dto.IdempotencyKey
        };

        await uow.PagosRealizados.AddAsync(pagoRealizado, ct);

        // Actualizar estado del pago programado
        pagoProgramado.Estado = esTardio ? EstadoPago.PagadoConMulta : EstadoPago.Pagado;
        pagoProgramado.MultaAplicada = multa;
        await uow.PagosProgramados.UpdateAsync(pagoProgramado, ct);

        // Avanzar semana actual del crédito
        credito.SemanaActual++;
        if (credito.SemanaActual > credito.TotalSemanas + credito.SemanasCastigo)
        {
            credito.Estado = EstadoCredito.Liquidado;
            credito.FechaFinReal = DateOnly.FromDateTime(ahora);
        }
        else
        {
            credito.Estado = EstadoCredito.AlCorriente;
        }

        await uow.Creditos.UpdateAsync(credito, ct);
        await uow.SaveChangesAsync(ct);

        return new PagoRealizadoResponseDto(
            pagoRealizado.Id,
            pagoRealizado.MontoPagado,
            pagoRealizado.FechaHoraPago.ToString("yyyy-MM-dd HH:mm"),
            pagoRealizado.PagoTardio,
            pagoRealizado.MultaCobrada,
            pagoRealizado.MetodoPago.ToString(),
            pagoRealizado.Observaciones);
    }

    public async Task RegistrarPagoFallidoAsync(
        PagoFallidoDto dto, Guid empleadoId, CancellationToken ct = default)
    {
        var pagoProgramado = await uow.PagosProgramados
            .GetByIdAsync(dto.PagoProgramadoId, ct)
            ?? throw new KeyNotFoundException("Pago programado no encontrado.");

        pagoProgramado.Estado = EstadoPago.Fallido;
        await uow.PagosProgramados.UpdateAsync(pagoProgramado, ct);
        await uow.SaveChangesAsync(ct);

        // Regla #1 — agregar semana de castigo
        await creditoService.AgregarSemanaCastigoAsync(
            pagoProgramado.CreditoId, ct);
    }

    public async Task<CreditoResponseDto> RenovarAsync(
        Guid creditoId, Guid empleadoId, CancellationToken ct = default)
    {
        var credito = await uow.Creditos.GetByIdAsync(creditoId, ct)
            ?? throw new KeyNotFoundException("Crédito no encontrado.");

        // Regla #6
        if (!creditoService.PuedeRenovar(credito))
            throw new InvalidOperationException(
                "El cliente no puede renovar. Debe ser cumplido y estar en semana 9 o posterior.");

        // Obtener solicitud original para el plazo
        var solicitud = await uow.Solicitudes.GetByIdAsync(credito.SolicitudId, ct);

        var monto = credito.MontoOtorgado;
        var semanas = solicitud?.PlazoSemanas ?? credito.TotalSemanas;
        var montoSemanal = Math.Round(monto / semanas, 2);
        var fechaInicio = DateOnly.FromDateTime(DateTime.Today);

        var nuevoCredito = new Credito
        {
            SolicitudId = credito.SolicitudId,
            ClienteId = credito.ClienteId,
            EmpleadoId = empleadoId,
            MontoOtorgado = monto,
            TotalSemanas = (short)semanas,
            MontoSemanal = montoSemanal,
            MultaPorCadaMil = 50m,
            HoraLimitePago = new TimeOnly(5, 30),
            FechaInicio = fechaInicio,
            FechaFinEstimada = fechaInicio.AddDays(semanas * 7),
            Estado = EstadoCredito.Activo,
            ClienteCumplido = true,
            EsRenovacion = true,
            CreditoOrigenId = creditoId
        };

        await uow.Creditos.AddAsync(nuevoCredito, ct);

        // Marcar crédito anterior como liquidado
        credito.Estado = EstadoCredito.Liquidado;
        credito.FechaFinReal = fechaInicio;
        await uow.Creditos.UpdateAsync(credito, ct);
        await uow.SaveChangesAsync(ct);

        await creditoService.GenerarCalendarioPagosAsync(nuevoCredito.Id, ct);

        await uow.HistorialEstados.AddAsync(new HistorialEstadoCredito
        {
            CreditoId = nuevoCredito.Id,
            EstadoNuevo = EstadoCredito.Activo,
            Motivo = $"Renovación del crédito {creditoId}.",
            EmpleadoId = empleadoId
        }, ct);

        await uow.SaveChangesAsync(ct);

        var pagos = await uow.PagosProgramados
            .FindAsync(p => p.CreditoId == nuevoCredito.Id, ct);

        return MapToDto(nuevoCredito, pagos.ToList());
    }

    public async Task<IEnumerable<PagoProgramadoResponseDto>> ObtenerCobrosHoyAsync(
        CancellationToken ct = default)
    {
        var hoy = DateOnly.FromDateTime(DateTime.Today);
        var pagos = await uow.PagosProgramados
            .FindAsync(p => p.FechaLimite == hoy &&
                            p.Estado == EstadoPago.Pendiente, ct);

        return pagos.Select(MapPagoToDto).ToList();
    }

    // ---------------------------------------------------------------
    //  MAPPERS
    // ---------------------------------------------------------------
    private CreditoResponseDto MapToDto(Credito c, List<PagoProgramado> pagos) => new(
        c.Id,
        c.ClienteId,
        c.Cliente?.Nombre + " " + c.Cliente?.ApellidoPaterno ?? "N/A",
        c.MontoOtorgado,
        c.TotalSemanas,
        c.MontoSemanal,
        c.MultaPorCadaMil,
        c.HoraLimitePago.ToString("HH:mm"),
        c.FechaInicio.ToString("yyyy-MM-dd"),
        c.FechaFinEstimada.ToString("yyyy-MM-dd"),
        c.FechaFinReal?.ToString("yyyy-MM-dd"),
        c.Estado.ToString(),
        c.ClienteCumplido,
        c.SemanasCastigo,
        c.SemanaActual,
        creditoService.PuedeRenovar(c),
        c.EsRenovacion,
        pagos.OrderBy(p => p.NumeroSemana).Select(MapPagoToDto).ToList());

    private static PagoProgramadoResponseDto MapPagoToDto(PagoProgramado p) => new(
    p.Id,
    p.CreditoId,
    p.NumeroSemana,
    p.FechaLimite.ToString("yyyy-MM-dd"),
    p.MontoBase,
    p.MultaAplicada,
    p.TotalAPagar,
    p.Tipo.ToString(),
    p.Estado.ToString(),
    p.PagoRealizado is null ? null : new PagoRealizadoResponseDto(
        p.PagoRealizado.Id,
        p.PagoRealizado.MontoPagado,
        p.PagoRealizado.FechaHoraPago.ToString("yyyy-MM-dd HH:mm"),
        p.PagoRealizado.PagoTardio,
        p.PagoRealizado.MultaCobrada,
        p.PagoRealizado.MetodoPago.ToString(),
        p.PagoRealizado.Observaciones));
}