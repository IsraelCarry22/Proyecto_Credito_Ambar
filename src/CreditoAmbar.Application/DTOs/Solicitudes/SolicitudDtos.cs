namespace CreditoAmbar.Application.DTOs.Solicitudes;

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

public record CrearSolicitudDto(
    Guid ClienteId,
    Guid GarantiaId,
    Guid AvalId,
    decimal MontoSolicitado,
    int PlazoSemanas
);

public record ResolverSolicitudDto(
    string Decision,        // "aprobar" | "aprobar_monto_menor" | "rechazar"
    decimal? MontoAprobado,
    string? MotivoRechazo
);