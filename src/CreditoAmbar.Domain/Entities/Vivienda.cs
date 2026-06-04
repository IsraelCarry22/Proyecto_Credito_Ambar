using CreditoAmbar.Domain.Enums;

namespace CreditoAmbar.Domain.Entities;

public class Vivienda : BaseEntity
{
    public Guid ClienteId { get; set; }
    public TipoVivienda Tipo { get; set; } = TipoVivienda.Propia;
    public string Calle { get; set; } = string.Empty;
    public string? NumeroExterior { get; set; }
    public string? NumeroInterior { get; set; }
    public string Colonia { get; set; } = string.Empty;
    public string Municipio { get; set; } = string.Empty;
    public string Estado { get; set; } = string.Empty;
    public string CodigoPostal { get; set; } = string.Empty;
    public string? Referencia { get; set; }
    public decimal? Latitud { get; set; }
    public decimal? Longitud { get; set; }
    public string? FotoUrl { get; set; }

    // Navegación
    public Cliente Cliente { get; set; } = null!;
}