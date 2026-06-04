using CreditoAmbar.Application.DTOs.Avales;
using CreditoAmbar.Application.DTOs.Garantias;
using CreditoAmbar.Application.DTOs.Viviendas;

namespace CreditoAmbar.Application.DTOs.Clientes;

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

public record CrearClienteDto(
    string Nombre,
    string ApellidoPaterno,
    string? ApellidoMaterno,
    string? Curp,
    string? Rfc,
    string? FechaNacimiento,
    string TelefonoCelular,
    string? TelefonoAdicional,
    string? Email
);

public record ActualizarClienteDto(
    string Nombre,
    string ApellidoPaterno,
    string? ApellidoMaterno,
    string? Curp,
    string? Rfc,
    string? FechaNacimiento,
    string TelefonoCelular,
    string? TelefonoAdicional,
    string? Email
);