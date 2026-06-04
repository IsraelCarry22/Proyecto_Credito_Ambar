namespace CreditoAmbar.Web.DTOs;

public record ClienteResponseDto(
    Guid Id,
    string Nombre,
    string ApellidoPaterno,
    string? ApellidoMaterno,
    string NombreCompleto,
    string? Curp,
    string? Rfc,
    string? FechaNacimiento,
    string TelefonoCelular,
    string? TelefonoAdicional,
    string? Email,
    string? FotoUrl,
    bool Activo,
    bool EsClienteCumplido,
    int TotalCreditos,
    ViviendaResponseDto? Vivienda,
    List<GarantiaResponseDto>? Garantias,
    List<AvalResponseDto>? Avales
);

public record ViviendaResponseDto(
    Guid Id,
    string Tipo,
    string Calle,
    string? NumeroExterior,
    string? NumeroInterior,
    string Colonia,
    string Municipio,
    string Estado,
    string CodigoPostal,
    string? Referencia,
    decimal? Latitud,
    decimal? Longitud,
    string? FotoUrl
);

public record CrearClienteDto
{
    public string Nombre { get; set; } = string.Empty;
    public string ApellidoPaterno { get; set; } = string.Empty;
    public string? ApellidoMaterno { get; set; }
    public string? Curp { get; set; }
    public string? Rfc { get; set; }
    public string? FechaNacimiento { get; set; }
    public string TelefonoCelular { get; set; } = string.Empty;
    public string? TelefonoAdicional { get; set; }
    public string? Email { get; set; }
}

public record CrearViviendaDto
{
    public string Tipo { get; set; } = "Propia";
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
}

public record GarantiaResponseDto(
    Guid Id,
    string Descripcion,
    string Tipo,
    decimal ValorEstimado,
    string? Marca,
    string? Modelo,
    string? NumeroSerie,
    string? FotoUrl,
    string Estado,
    string? Observaciones
);

public record AvalResponseDto(
    Guid Id,
    string Nombre,
    string ApellidoPaterno,
    string? ApellidoMaterno,
    string NombreCompleto,
    string? Curp,
    string TelefonoCelular,
    string? TelefonoAdicional,
    string Direccion,
    string? FotoUrl,
    bool Activo
);