using CreditoAmbar.Application.DTOs.Common;
using CreditoAmbar.Application.DTOs.Creditos;
using CreditoAmbar.Application.DTOs.Pagos;
using CreditoAmbar.Application.Interfaces;
using FluentValidation;
using System.Security.Claims;

namespace CreditoAmbar.API.Endpoints;

public static class CreditoEndpoints
{
    public static void MapCreditoEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/creditos")
            .WithTags("Créditos")
            .RequireAuthorization();

        // GET /api/creditos
        group.MapGet("/", async (
            ICreditoAppService service,
            int pagina, int tamanoPagina,
            CancellationToken ct) =>
        {
            var result = await service.ObtenerTodosAsync(
                new PaginacionDto(pagina, tamanoPagina), ct);
            return Results.Ok(result);
        })
        .WithSummary("Obtener todos los créditos activos");

        // GET /api/creditos/{id}
        group.MapGet("/{id:guid}", async (
            Guid id, ICreditoAppService service, CancellationToken ct) =>
        {
            var result = await service.ObtenerPorIdAsync(id, ct);
            return result is null
                ? Results.NotFound(new ApiResponse<object>(false, "Crédito no encontrado.", null))
                : Results.Ok(new ApiResponse<CreditoResponseDto>(true, "OK", result));
        })
        .WithSummary("Obtener crédito por ID con calendario de pagos");

        // GET /api/creditos/cobros-hoy
        group.MapGet("/cobros-hoy", async (
            ICreditoAppService service, CancellationToken ct) =>
        {
            var result = await service.ObtenerCobrosHoyAsync(ct);
            return Results.Ok(new ApiResponse<IEnumerable<PagoProgramadoResponseDto>>(
                true, "Cobros del día.", result));
        })
        .WithSummary("Obtener pagos pendientes del día de hoy");

        // POST /api/creditos/desde-solicitud/{solicitudId}
        group.MapPost("/desde-solicitud/{solicitudId:guid}", async (
            Guid solicitudId,
            ICreditoAppService service,
            ClaimsPrincipal user,
            CancellationToken ct) =>
        {
            var empleadoId = Guid.Parse(user.FindFirstValue(ClaimTypes.NameIdentifier)!);
            var result = await service.CrearDesdeAprobacionAsync(solicitudId, empleadoId, ct);
            return Results.Created($"/api/creditos/{result.Id}",
                new ApiResponse<CreditoResponseDto>(true, "Crédito creado.", result));
        })
        .WithSummary("Crear crédito a partir de solicitud aprobada");

        // POST /api/creditos/pagos
        group.MapPost("/pagos", async (
            RegistrarPagoDto dto,
            ICreditoAppService service,
            IValidator<RegistrarPagoDto> validator,
            ClaimsPrincipal user,
            CancellationToken ct) =>
        {
            var validation = await validator.ValidateAsync(dto, ct);
            if (!validation.IsValid)
                return Results.BadRequest(new ApiResponse<object>(
                    false, "Datos inválidos.", null,
                    validation.Errors.Select(e => e.ErrorMessage).ToList()));

            var empleadoId = Guid.Parse(user.FindFirstValue(ClaimTypes.NameIdentifier)!);
            var result = await service.RegistrarPagoAsync(dto, empleadoId, ct);
            return Results.Ok(new ApiResponse<PagoRealizadoResponseDto>(
                true, "Pago registrado.", result));
        })
        .WithSummary("Registrar pago semanal");

        // POST /api/creditos/pagos/fallido
        group.MapPost("/pagos/fallido", async (
            PagoFallidoDto dto,
            ICreditoAppService service,
            ClaimsPrincipal user,
            CancellationToken ct) =>
        {
            var empleadoId = Guid.Parse(user.FindFirstValue(ClaimTypes.NameIdentifier)!);
            await service.RegistrarPagoFallidoAsync(dto, empleadoId, ct);
            return Results.Ok(new ApiResponse<object>(
                true, "Pago fallido registrado. Se agregó semana de castigo.", null));
        })
        .WithSummary("Registrar pago fallido — agrega semana de castigo");

        // POST /api/creditos/{id}/renovar
        group.MapPost("/{id:guid}/renovar", async (
            Guid id,
            ICreditoAppService service,
            ClaimsPrincipal user,
            CancellationToken ct) =>
        {
            var empleadoId = Guid.Parse(user.FindFirstValue(ClaimTypes.NameIdentifier)!);
            var result = await service.RenovarAsync(id, empleadoId, ct);
            return Results.Ok(new ApiResponse<CreditoResponseDto>(
                true, "Crédito renovado.", result));
        })
        .WithSummary("Renovar crédito desde semana 9 (cliente cumplido)");
    }
}