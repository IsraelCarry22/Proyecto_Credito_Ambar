namespace CreditoAmbar.Application.DTOs.Garantias;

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

public record CrearGarantiaDto(
    string Descripcion,
    string Tipo,
    decimal ValorEstimado,
    string? Marca,
    string? Modelo,
    string? NumeroSerie,
    string? Observaciones
);