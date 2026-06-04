using CreditoAmbar.Domain.Enums;

namespace CreditoAmbar.Domain.Entities;

public class CreditoGarantia
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid CreditoId { get; set; }
    public Guid GarantiaId { get; set; }
    public EstadoGarantia Estado { get; set; } = EstadoGarantia.EnCredito;
    public DateTime FechaVinculacion { get; set; } = DateTime.UtcNow;
    public DateTime? FechaEntrega { get; set; }
    public DateTime? FechaDevolucion { get; set; }
    public string? Observaciones { get; set; }

    // Navegación
    public Credito Credito { get; set; } = null!;
    public Garantia Garantia { get; set; } = null!;
}