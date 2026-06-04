using CreditoAmbar.Application.DTOs.Common;
using CreditoAmbar.Application.DTOs.Solicitudes;
using CreditoAmbar.Application.Interfaces;
using FluentValidation;
using System.Security.Claims;

namespace CreditoAmbar.API.Endpoints;

public static class SolicitudEndpoints
{
    public static void MapSolicitudEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/solicitudes")
            .WithTags("Solicitudes de Crédito")
            .RequireAuthorization();

        // GET /api/solicitudes
        group.MapGet("/", async (
            ISolicitudAppService service,
            int pagina, int tamanoPagina,
            CancellationToken ct) =>
        {
            var result = await service.ObtenerTodasAsync(
                new PaginacionDto(pagina, tamanoPagina), ct);
            return Results.Ok(result);
        })
        .WithSummary("Obtener todas las solicitudes");

        // GET /api/solicitudes/{id}
        group.MapGet("/{id:guid}", async (
            Guid id, ISolicitudAppService service, CancellationToken ct) =>
        {
            var result = await service.ObtenerPorIdAsync(id, ct);
            return result is null
                ? Results.NotFound(new ApiResponse<object>(false, "Solicitud no encontrada.", null))
                : Results.Ok(new ApiResponse<SolicitudResponseDto>(true, "OK", result));
        })
        .WithSummary("Obtener solicitud por ID");

        // POST /api/solicitudes
        group.MapPost("/", async (
            CrearSolicitudDto dto,
            ISolicitudAppService service,
            IValidator<CrearSolicitudDto> validator,
            ClaimsPrincipal user,
            HttpRequest request,
            CancellationToken ct) =>
        {
            var validation = await validator.ValidateAsync(dto, ct);
            if (!validation.IsValid)
                return Results.BadRequest(new ApiResponse<object>(
                    false, "Datos inválidos.", null,
                    validation.Errors.Select(e => e.ErrorMessage).ToList()));

            // Idempotency-Key es obligatoria en este endpoint
            if (!request.Headers.TryGetValue("Idempotency-Key", out var iKey)
                || string.IsNullOrWhiteSpace(iKey))
                return Results.BadRequest(new ApiResponse<object>(
                    false, "El header Idempotency-Key es requerido.", null));

            var empleadoId = Guid.Parse(user.FindFirstValue(ClaimTypes.NameIdentifier)!);
            var result = await service.CrearAsync(dto, empleadoId, iKey.ToString(), ct);

            return Results.Created($"/api/solicitudes/{result.Id}",
                new ApiResponse<SolicitudResponseDto>(true, "Solicitud creada.", result));
        })
        .WithSummary("Crear solicitud de crédito");

        // PUT /api/solicitudes/{id}/resolver
        group.MapPut("/{id:guid}/resolver", async (
            Guid id,
            ResolverSolicitudDto dto,
            ISolicitudAppService service,
            IValidator<ResolverSolicitudDto> validator,
            ClaimsPrincipal user,
            CancellationToken ct) =>
        {
            var validation = await validator.ValidateAsync(dto, ct);
            if (!validation.IsValid)
                return Results.BadRequest(new ApiResponse<object>(
                    false, "Datos inválidos.", null,
                    validation.Errors.Select(e => e.ErrorMessage).ToList()));

            var empleadoId = Guid.Parse(user.FindFirstValue(ClaimTypes.NameIdentifier)!);
            var result = await service.ResolverAsync(id, dto, empleadoId, ct);
            return Results.Ok(new ApiResponse<SolicitudResponseDto>(
                true, "Solicitud resuelta.", result));
        })
        .WithSummary("Aprobar o rechazar solicitud");
    }
}