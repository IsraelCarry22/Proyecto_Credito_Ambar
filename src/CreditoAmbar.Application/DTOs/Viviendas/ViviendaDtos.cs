namespace CreditoAmbar.Application.DTOs.Viviendas;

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

public record CrearViviendaDto(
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
    decimal? Longitud
);