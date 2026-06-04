using CreditoAmbar.Domain.Enums;

namespace CreditoAmbar.Domain.Entities;

public class Credito : BaseEntity
{
    public Guid SolicitudId { get; set; }
    public Guid ClienteId { get; set; }
    public Guid EmpleadoId { get; set; }
    public decimal MontoOtorgado { get; set; }
    public short TotalSemanas { get; set; }
    public decimal MontoSemanal { get; set; }
    public decimal MultaPorCadaMil { get; set; } = 50m;
    public TimeOnly HoraLimitePago { get; set; } = new TimeOnly(5, 30);
    public DateOnly FechaInicio { get; set; }
    public DateOnly FechaFinEstimada { get; set; }
    public DateOnly? FechaFinReal { get; set; }
    public EstadoCredito Estado { get; set; } = EstadoCredito.Activo;
    public bool ClienteCumplido { get; set; } = true;
    public short SemanasCastigo { get; set; } = 0;
    public short SemanaActual { get; set; } = 1;
    public bool EsRenovacion { get; set; } = false;
    public Guid? CreditoOrigenId { get; set; }

    // Navegación
    public SolicitudCredito Solicitud { get; set; } = null!;
    public Cliente Cliente { get; set; } = null!;
    public Empleado Empleado { get; set; } = null!;
    public Credito? CreditoOrigen { get; set; }
    public ICollection<PagoProgramado> PagosProgramados { get; set; } = [];
    public ICollection<HistorialEstadoCredito> Historial { get; set; } = [];
    public ICollection<CreditoGarantia> CreditoGarantias { get; set; } = [];
}