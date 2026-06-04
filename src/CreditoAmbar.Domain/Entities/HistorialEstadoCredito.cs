using CreditoAmbar.Domain.Enums;

namespace CreditoAmbar.Domain.Entities;

public class HistorialEstadoCredito
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid CreditoId { get; set; }
    public EstadoCredito? EstadoAnterior { get; set; }
    public EstadoCredito EstadoNuevo { get; set; }
    public string? Motivo { get; set; }
    public Guid? EmpleadoId { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // Navegación
    public Credito Credito { get; set; } = null!;
    public Empleado? Empleado { get; set; }
}