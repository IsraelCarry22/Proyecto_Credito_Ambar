namespace CreditoAmbar.Application.DTOs.Referencias;

public record ReferenciaResponseDto(
    Guid Id,
    string NombreCompleto,
    string Parentesco,
    string Telefono,
    string? Direccion
);

public record CrearReferenciaDto(
    string NombreCompleto,
    string Parentesco,
    string Telefono,
    string? Direccion
);