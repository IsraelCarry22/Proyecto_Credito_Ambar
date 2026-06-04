namespace CreditoAmbar.Application.DTOs.Pagos;

public record PagoProgramadoResponseDto(
    Guid Id,
    Guid CreditoId,
    int NumeroSemana,
    string FechaLimite,
    decimal MontoBase,
    decimal MultaAplicada,
    decimal TotalAPagar,
    string Tipo,
    string Estado,
    PagoRealizadoResponseDto? PagoRealizado
);

public record PagoRealizadoResponseDto(
    Guid Id,
    decimal MontoPagado,
    string FechaHoraPago,
    bool PagoTardio,
    decimal MultaCobrada,
    string MetodoPago,
    string? Observaciones
);

public record RegistrarPagoDto(
    Guid PagoProgramadoId,
    decimal MontoPagado,
    string MetodoPago,
    string? Observaciones,
    string IdempotencyKey
);

public record PagoFallidoDto(
    Guid PagoProgramadoId,
    string? Observaciones
);