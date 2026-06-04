using CreditoAmbar.Domain.Enums;

namespace CreditoAmbar.Domain.Entities;

public class PagoRealizado
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid PagoProgramadoId { get; set; }
    public Guid EmpleadoId { get; set; }
    public decimal MontoPagado { get; set; }
    public DateTime FechaHoraPago { get; set; } = DateTime.UtcNow;
    public bool PagoTardio { get; set; } = false;
    public decimal MultaCobrada { get; set; } = 0m;
    public MetodoPago MetodoPago { get; set; } = MetodoPago.Efectivo;
    public string? Observaciones { get; set; }
    public string IdempotencyKey { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // Navegación
    public PagoProgramado PagoProgramado { get; set; } = null!;
    public Empleado Empleado { get; set; } = null!;
}