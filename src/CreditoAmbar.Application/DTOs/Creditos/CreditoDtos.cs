using CreditoAmbar.Application.DTOs.Pagos;

namespace CreditoAmbar.Application.DTOs.Creditos;

public record CreditoResponseDto(
    Guid Id,
    Guid ClienteId,
    string ClienteNombre,
    decimal MontoOtorgado,
    int TotalSemanas,
    decimal MontoSemanal,
    decimal MultaPorCadaMil,
    string HoraLimitePago,
    string FechaInicio,
    string FechaFinEstimada,
    string? FechaFinReal,
    string Estado,
    bool ClienteCumplido,
    int SemanasCastigo,
    int SemanaActual,
    bool PuedeRenovar,
    bool EsRenovacion,
    List<PagoProgramadoResponseDto> Pagos
);

public record CreditoResumenDto(
    Guid Id,
    Guid ClienteId,
    string ClienteNombre,
    string TelefonoCelular,
    decimal MontoOtorgado,
    decimal MontoSemanal,
    string Estado,
    bool ClienteCumplido,
    int SemanaActual,
    int TotalSemanas,
    bool PuedeRenovar,
    string FechaFinEstimada
);