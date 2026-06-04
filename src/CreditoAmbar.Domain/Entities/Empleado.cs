namespace CreditoAmbar.Domain.Entities;

public class Empleado : BaseEntity
{
    public string Nombre { get; set; } = string.Empty;
    public string ApellidoPaterno { get; set; } = string.Empty;
    public string? ApellidoMaterno { get; set; }
    public string Email { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public string? Telefono { get; set; }
    public string Cargo { get; set; } = "Agente";
    public string? FotoUrl { get; set; }
    public bool Activo { get; set; } = true;

    // Navegación
    public ICollection<Cliente> ClientesRegistrados { get; set; } = [];
    public ICollection<SolicitudCredito> SolicitudesGestionadas { get; set; } = [];
}