namespace CreditoAmbar.Web.DTOs;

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
    List<PagoProgramadoDto> Pagos
);

public record PagoProgramadoDto(
    Guid Id,
    Guid CreditoId,
    int NumeroSemana,
    string FechaLimite,
    decimal MontoBase,
    decimal MultaAplicada,
    decimal TotalAPagar,
    string Tipo,
    string Estado,
    PagoRealizadoDto? PagoRealizado
);

public record PagoRealizadoDto(
    Guid Id,
    decimal MontoPagado,
    string FechaHoraPago,
    bool PagoTardio,
    decimal MultaCobrada,
    string MetodoPago,
    string? Observaciones
);

public record RegistrarPagoDto
{
    public Guid PagoProgramadoId { get; set; }
    public decimal MontoPagado { get; set; }
    public string MetodoPago { get; set; } = "efectivo";
    public string? Observaciones { get; set; }
    public string IdempotencyKey { get; set; } = Guid.NewGuid().ToString();
}

public record SolicitudResponseDto(
    Guid Id,
    Guid ClienteId,
    string ClienteNombre,
    Guid GarantiaId,
    string GarantiaDescripcion,
    Guid AvalId,
    string AvalNombre,
    decimal MontoSolicitado,
    int PlazoSemanas,
    string Estado,
    decimal? MontoAprobado,
    string? MotivoRechazo,
    DateTime FechaSolicitud,
    DateTime? FechaResolucion
);

public record CrearSolicitudDto
{
    public Guid ClienteId { get; set; }
    public Guid GarantiaId { get; set; }
    public Guid AvalId { get; set; }
    public decimal MontoSolicitado { get; set; }
    public int PlazoSemanas { get; set; }
}

public record ResolverSolicitudDto
{
    public string Decision { get; set; } = string.Empty;
    public decimal? MontoAprobado { get; set; }
    public string? MotivoRechazo { get; set; }
}

public record PagoFallidoDto
{
    public Guid PagoProgramadoId { get; set; }
    public string? Observaciones { get; set; }
}