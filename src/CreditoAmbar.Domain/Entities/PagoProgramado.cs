using CreditoAmbar.Domain.Enums;

namespace CreditoAmbar.Domain.Entities;

public class PagoProgramado : BaseEntity
{
    public Guid CreditoId { get; set; }
    public short NumeroSemana { get; set; }
    public DateOnly FechaLimite { get; set; }
    public decimal MontoBase { get; set; }
    public decimal MultaAplicada { get; set; } = 0m;
    public decimal TotalAPagar { get; private set; }  // columna generada en BD
    public TipoPago Tipo { get; set; } = TipoPago.Normal;
    public EstadoPago Estado { get; set; } = EstadoPago.Pendiente;

    // Navegación
    public Credito Credito { get; set; } = null!;
    public PagoRealizado? PagoRealizado { get; set; }
}