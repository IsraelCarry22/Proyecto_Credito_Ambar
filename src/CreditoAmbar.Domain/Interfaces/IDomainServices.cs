using CreditoAmbar.Domain.Entities;

namespace CreditoAmbar.Domain.Interfaces;

public interface ICreditoService
{
    /// <summary>Regla #1 — agrega semana extra de castigo por pago fallido.</summary>
    Task AgregarSemanaCastigoAsync(Guid creditoId, CancellationToken ct = default);

    /// <summary>Regla #2 — $50 multa por cada $1,000 prestados si paga tarde.</summary>
    decimal CalcularMulta(decimal montoOtorgado, decimal multaPorCadaMil = 50m);

    /// <summary>Genera el calendario semanal de pagos (siempre viernes).</summary>
    Task GenerarCalendarioPagosAsync(Guid creditoId, CancellationToken ct = default);

    /// <summary>Regla #6 — cliente cumplido puede renovar desde semana 9.</summary>
    bool PuedeRenovar(Credito credito);

    /// <summary>Regla #2 — verifica si el pago llegó después de las 5:30 AM del viernes.</summary>
    bool EsPagoTardio(DateOnly fechaLimite, DateTime fechaHoraPago);
}

public interface IArchivoService
{
    Task<string> GuardarFotoAsync(Stream archivo, string nombreArchivo, string carpeta);
    Task EliminarFotoAsync(string url);
}