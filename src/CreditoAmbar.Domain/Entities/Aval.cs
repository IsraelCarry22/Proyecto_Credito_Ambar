namespace CreditoAmbar.Domain.Entities;

public class Aval : BaseEntity
{
    public Guid ClienteId { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string ApellidoPaterno { get; set; } = string.Empty;
    public string? ApellidoMaterno { get; set; }
    public string? Curp { get; set; }
    public string TelefonoCelular { get; set; } = string.Empty;
    public string? TelefonoAdicional { get; set; }
    public string Direccion { get; set; } = string.Empty;
    public string? FotoUrl { get; set; }
    public bool Activo { get; set; } = true;

    // Navegación
    public Cliente Cliente { get; set; } = null!;
}