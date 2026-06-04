using CreditoAmbar.Domain.Entities;
using CreditoAmbar.Domain.Enums;
using CreditoAmbar.Domain.Interfaces;

namespace CreditoAmbar.Infrastructure.Servicess;

public class CreditoService(IUnitOfWork uow) : ICreditoService
{
    // ---------------------------------------------------------------
    //  Regla #2: $50 multa por cada $1,000 prestados si paga tarde
    // ---------------------------------------------------------------
    public decimal CalcularMulta(decimal montoOtorgado, decimal multaPorCadaMil = 50m)
        => Math.Floor(montoOtorgado / 1000m) * multaPorCadaMil;

    // ---------------------------------------------------------------
    //  Regla #2: pago tardío si llega después de las 5:30 AM del viernes
    // ---------------------------------------------------------------
    public bool EsPagoTardio(DateOnly fechaLimite, DateTime fechaHoraPago)
    {
        // Verificar que sea viernes
        if (fechaHoraPago.DayOfWeek != DayOfWeek.Friday)
            return true; // Si no es viernes, definitivamente es tardío

        var horaLimite = new TimeOnly(5, 30);
        var horaPago = TimeOnly.FromDateTime(fechaHoraPago);

        return horaPago > horaLimite;
    }

    // ---------------------------------------------------------------
    //  Regla #6: puede renovar si es cumplido y está en semana >= 9
    // ---------------------------------------------------------------
    public bool PuedeRenovar(Credito credito)
        => credito.ClienteCumplido && credito.SemanaActual >= 9;

    // ---------------------------------------------------------------
    //  Genera el calendario de pagos — siempre viernes
    // ---------------------------------------------------------------
    public async Task GenerarCalendarioPagosAsync(
        Guid creditoId, CancellationToken ct = default)
    {
        var credito = await uow.Creditos.GetByIdAsync(creditoId, ct)
            ?? throw new KeyNotFoundException("Crédito no encontrado.");

        // Calcular el primer viernes desde la fecha de inicio
        var fechaInicio = credito.FechaInicio.ToDateTime(TimeOnly.MinValue);
        var diasHastaViernes = ((int)DayOfWeek.Friday - (int)fechaInicio.DayOfWeek + 7) % 7;
        var primerViernes = DateOnly.FromDateTime(fechaInicio.AddDays(diasHastaViernes));

        for (short i = 1; i <= credito.TotalSemanas; i++)
        {
            var fechaPago = primerViernes.AddDays((i - 1) * 7);

            await uow.PagosProgramados.AddAsync(new PagoProgramado
            {
                CreditoId = creditoId,
                NumeroSemana = i,
                FechaLimite = fechaPago,
                MontoBase = credito.MontoSemanal,
                Tipo = TipoPago.Normal,
                Estado = EstadoPago.Pendiente
            }, ct);
        }

        await uow.SaveChangesAsync(ct);
    }

    // ---------------------------------------------------------------
    //  Regla #1: agrega semana extra de castigo por pago fallido
    // ---------------------------------------------------------------
    public async Task AgregarSemanaCastigoAsync(
        Guid creditoId, CancellationToken ct = default)
    {
        var credito = await uow.Creditos.GetByIdAsync(creditoId, ct)
            ?? throw new KeyNotFoundException("Crédito no encontrado.");

        // Obtener el último pago programado
        var pagos = await uow.PagosProgramados
            .FindAsync(p => p.CreditoId == creditoId, ct);
        var ultimoPago = pagos.OrderByDescending(p => p.NumeroSemana).First();

        // Agregar semana extra de castigo al final
        await uow.PagosProgramados.AddAsync(new PagoProgramado
        {
            CreditoId = creditoId,
            NumeroSemana = (short)(ultimoPago.NumeroSemana + 1),
            FechaLimite = ultimoPago.FechaLimite.AddDays(7),
            MontoBase = credito.MontoSemanal,
            Tipo = TipoPago.Castigo,
            Estado = EstadoPago.Pendiente
        }, ct);

        // Actualizar crédito
        credito.SemanasCastigo++;
        credito.ClienteCumplido = false;
        credito.Estado = EstadoCredito.EnCastigo;
        credito.FechaFinEstimada = credito.FechaFinEstimada.AddDays(7);

        await uow.Creditos.UpdateAsync(credito, ct);

        // Registrar en historial
        await uow.HistorialEstados.AddAsync(new HistorialEstadoCredito
        {
            CreditoId = creditoId,
            EstadoAnterior = EstadoCredito.Activo,
            EstadoNuevo = EstadoCredito.EnCastigo,
            Motivo = "Pago fallido — semana de castigo agregada."
        }, ct);

        await uow.SaveChangesAsync(ct);
    }
}