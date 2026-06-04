using CreditoAmbar.Domain.Enums;

namespace CreditoAmbar.Domain.Entities;

public class Garantia : BaseEntity
{
    public Guid ClienteId { get; set; }
    public string Descripcion { get; set; } = string.Empty;
    public TipoGarantia Tipo { get; set; } = TipoGarantia.Otro;
    public decimal ValorEstimado { get; set; }
    public string? Marca { get; set; }
    public string? Modelo { get; set; }
    public string? NumeroSerie { get; set; }
    public string? FotoUrl { get; set; }
    public EstadoGarantia Estado { get; set; } = EstadoGarantia.Libre;
    public string? Observaciones { get; set; }

    // Navegación
    public Cliente Cliente { get; set; } = null!;
    public ICollection<CreditoGarantia> CreditoGarantias { get; set; } = [];
}