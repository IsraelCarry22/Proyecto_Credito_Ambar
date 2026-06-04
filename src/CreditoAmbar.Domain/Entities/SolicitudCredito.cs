using CreditoAmbar.Domain.Enums;

namespace CreditoAmbar.Domain.Entities;

public class SolicitudCredito : BaseEntity
{
    public Guid ClienteId { get; set; }
    public Guid EmpleadoId { get; set; }
    public Guid GarantiaId { get; set; }
    public Guid AvalId { get; set; }
    public decimal MontoSolicitado { get; set; }
    public short PlazoSemanas { get; set; }
    public EstadoSolicitud Estado { get; set; } = EstadoSolicitud.Pendiente;
    public decimal? MontoAprobado { get; set; }
    public string? MotivoRechazo { get; set; }
    public Guid? EmpleadoResolucionId { get; set; }
    public DateTime FechaSolicitud { get; set; } = DateTime.UtcNow;
    public DateTime? FechaResolucion { get; set; }
    public string IdempotencyKey { get; set; } = string.Empty;

    // Navegación
    public Cliente Cliente { get; set; } = null!;
    public Empleado Empleado { get; set; } = null!;
    public Garantia Garantia { get; set; } = null!;
    public Aval Aval { get; set; } = null!;
    public Empleado? EmpleadoResolucion { get; set; }
    public Credito? Credito { get; set; }
}