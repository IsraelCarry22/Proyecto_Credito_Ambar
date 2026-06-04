namespace CreditoAmbar.Application.DTOs.Avales;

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

public record CrearAvalDto(
    string Nombre,
    string ApellidoPaterno,
    string? ApellidoMaterno,
    string? Curp,
    string TelefonoCelular,
    string? TelefonoAdicional,
    string Direccion
);