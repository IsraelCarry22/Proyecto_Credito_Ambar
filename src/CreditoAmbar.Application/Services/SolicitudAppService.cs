using CreditoAmbar.Application.DTOs.Common;
using CreditoAmbar.Application.DTOs.Solicitudes;
using CreditoAmbar.Application.Interfaces;
using CreditoAmbar.Domain.Entities;
using CreditoAmbar.Domain.Enums;
using CreditoAmbar.Domain.Interfaces;

namespace CreditoAmbar.Application.Services;

public class SolicitudAppService(IUnitOfWork uow) : ISolicitudAppService
{
    public async Task<PagedResponse<SolicitudResponseDto>> ObtenerTodasAsync(
        PaginacionDto paginacion, CancellationToken ct = default)
    {
        var todas = await uow.Solicitudes.GetAllAsync(ct);
        var total = todas.Count();
        var pagina = paginacion.Pagina <= 0 ? 1 : paginacion.Pagina;
        var tamano = paginacion.TamanoPagina <= 0 ? 20 : paginacion.TamanoPagina;

        var items = todas
            .OrderByDescending(s => s.FechaSolicitud)
            .Skip((pagina - 1) * tamano)
            .Take(tamano)
            .Select(MapToDto)
            .ToList();

        return new PagedResponse<SolicitudResponseDto>(
            true, "OK", items, total, pagina, tamano,
            (int)Math.Ceiling(total / (double)tamano));
    }

    public async Task<SolicitudResponseDto?> ObtenerPorIdAsync(
        Guid id, CancellationToken ct = default)
    {
        var solicitud = await uow.Solicitudes.GetByIdAsync(id, ct);
        return solicitud is null ? null : MapToDto(solicitud);
    }

    public async Task<SolicitudResponseDto> CrearAsync(
        CrearSolicitudDto dto, Guid empleadoId,
        string idempotencyKey, CancellationToken ct = default)
    {
        // Idempotencia: si ya existe la key, devolver la solicitud existente
        var existentes = await uow.Solicitudes.FindAsync(
            s => s.IdempotencyKey == idempotencyKey, ct);
        if (existentes.Any())
            return MapToDto(existentes.First());

        var solicitud = new SolicitudCredito
        {
            ClienteId = dto.ClienteId,
            EmpleadoId = empleadoId,
            GarantiaId = dto.GarantiaId,
            AvalId = dto.AvalId,
            MontoSolicitado = dto.MontoSolicitado,
            PlazoSemanas = (short)dto.PlazoSemanas,
            Estado = EstadoSolicitud.Pendiente,
            IdempotencyKey = idempotencyKey
        };

        await uow.Solicitudes.AddAsync(solicitud, ct);
        await uow.SaveChangesAsync(ct);
        return MapToDto(solicitud);
    }

    public async Task<SolicitudResponseDto> ResolverAsync(
        Guid id, ResolverSolicitudDto dto,
        Guid empleadoId, CancellationToken ct = default)
    {
        var solicitud = await uow.Solicitudes.GetByIdAsync(id, ct)
            ?? throw new KeyNotFoundException("Solicitud no encontrada.");

        if (solicitud.Estado != EstadoSolicitud.Pendiente &&
            solicitud.Estado != EstadoSolicitud.EnRevision)
            throw new InvalidOperationException("La solicitud ya fue resuelta.");

        solicitud.EmpleadoResolucionId = empleadoId;
        solicitud.FechaResolucion = DateTime.UtcNow;

        solicitud.Estado = dto.Decision.ToLower() switch
        {
            "aprobar" => EstadoSolicitud.Aprobada,
            "aprobar_monto_menor" => EstadoSolicitud.AprobadaMontoMenor,
            "rechazar" => EstadoSolicitud.Rechazada,
            _ => throw new ArgumentException("Decisión no válida.")
        };

        if (solicitud.Estado == EstadoSolicitud.AprobadaMontoMenor)
            solicitud.MontoAprobado = dto.MontoAprobado;

        if (solicitud.Estado == EstadoSolicitud.Aprobada)
            solicitud.MontoAprobado = solicitud.MontoSolicitado;

        if (solicitud.Estado == EstadoSolicitud.Rechazada)
            solicitud.MotivoRechazo = dto.MotivoRechazo;

        await uow.Solicitudes.UpdateAsync(solicitud, ct);
        await uow.SaveChangesAsync(ct);
        return MapToDto(solicitud);
    }

    private static SolicitudResponseDto MapToDto(SolicitudCredito s) => new(
        s.Id,
        s.ClienteId,
        s.Cliente?.Nombre + " " + s.Cliente?.ApellidoPaterno ?? "N/A",
        s.GarantiaId,
        s.Garantia?.Descripcion ?? "N/A",
        s.AvalId,
        s.Aval?.Nombre + " " + s.Aval?.ApellidoPaterno ?? "N/A",
        s.MontoSolicitado,
        s.PlazoSemanas,
        s.Estado.ToString(),
        s.MontoAprobado,
        s.MotivoRechazo,
        s.FechaSolicitud,
        s.FechaResolucion);
}