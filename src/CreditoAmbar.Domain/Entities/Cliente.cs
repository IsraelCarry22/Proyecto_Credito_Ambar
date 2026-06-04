namespace CreditoAmbar.Domain.Entities;

public class Cliente : BaseEntity
{
    public Guid EmpleadoRegistroId { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string ApellidoPaterno { get; set; } = string.Empty;
    public string? ApellidoMaterno { get; set; }
    public string? Curp { get; set; }
    public string? Rfc { get; set; }
    public DateOnly? FechaNacimiento { get; set; }
    public string TelefonoCelular { get; set; } = string.Empty;
    public string? TelefonoAdicional { get; set; }
    public string? Email { get; set; }
    public string? FotoUrl { get; set; }
    public bool Activo { get; set; } = true;
    public bool EsClienteCumplido { get; set; } = false;
    public short TotalCreditos { get; set; } = 0;

    // Navegación
    public Empleado EmpleadoRegistro { get; set; } = null!;
    public Vivienda? Vivienda { get; set; }
    public ICollection<ReferenciaPersonal> Referencias { get; set; } = [];
    public ICollection<Aval> Avales { get; set; } = [];
    public ICollection<Garantia> Garantias { get; set; } = [];
    public ICollection<Credito> Creditos { get; set; } = [];
}