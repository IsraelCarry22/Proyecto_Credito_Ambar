using CreditoAmbar.Application.DTOs.Avales;
using CreditoAmbar.Application.DTOs.Clientes;
using CreditoAmbar.Application.DTOs.Common;
using CreditoAmbar.Application.DTOs.Garantias;
using CreditoAmbar.Application.DTOs.Referencias;
using CreditoAmbar.Application.DTOs.Viviendas;
using CreditoAmbar.Application.Interfaces;
using FluentValidation;
using System.Security.Claims;

namespace CreditoAmbar.API.Endpoints;

public static class ClienteEndpoints
{
    public static void MapClienteEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/clientes")
            .WithTags("Clientes")
            .RequireAuthorization();

        // GET /api/clientes
        group.MapGet("/", async (
            IClienteAppService service,
            int pagina, int tamanoPagina, string? busqueda,
            CancellationToken ct) =>
        {
            var paginacion = new PaginacionDto(pagina, tamanoPagina, busqueda);
            var result = await service.ObtenerTodosAsync(paginacion, ct);
            return Results.Ok(result);
        })
        .WithSummary("Obtener todos los clientes paginados");

        // GET /api/clientes/{id}
        group.MapGet("/{id:guid}", async (
            Guid id, IClienteAppService service, CancellationToken ct) =>
        {
            var cliente = await service.ObtenerPorIdAsync(id, ct);
            return cliente is null
                ? Results.NotFound(new ApiResponse<object>(false, "Cliente no encontrado.", null))
                : Results.Ok(new ApiResponse<ClienteResponseDto>(true, "OK", cliente));
        })
        .WithSummary("Obtener cliente por ID");

        // POST /api/clientes
        group.MapPost("/", async (
            CrearClienteDto dto,
            IClienteAppService service,
            IValidator<CrearClienteDto> validator,
            ClaimsPrincipal user,
            CancellationToken ct) =>
        {
            var validation = await validator.ValidateAsync(dto, ct);
            if (!validation.IsValid)
                return Results.BadRequest(new ApiResponse<object>(
                    false, "Datos inválidos.", null,
                    validation.Errors.Select(e => e.ErrorMessage).ToList()));

            var empleadoId = Guid.Parse(user.FindFirstValue(ClaimTypes.NameIdentifier)!);
            var result = await service.CrearAsync(dto, empleadoId, ct);
            return Results.Created($"/api/clientes/{result.Id}",
                new ApiResponse<ClienteResponseDto>(true, "Cliente creado.", result));
        })
        .WithSummary("Crear nuevo cliente");

        // PUT /api/clientes/{id}
        group.MapPut("/{id:guid}", async (
            Guid id,
            ActualizarClienteDto dto,
            IClienteAppService service,
            CancellationToken ct) =>
        {
            var result = await service.ActualizarAsync(id, dto, ct);
            return Results.Ok(new ApiResponse<ClienteResponseDto>(true, "Cliente actualizado.", result));
        })
        .WithSummary("Actualizar cliente");

        // POST /api/clientes/{id}/foto
        group.MapPost("/{id:guid}/foto", async (
            Guid id,
            IFormFile foto,
            IClienteAppService service,
            CancellationToken ct) =>
        {
            using var stream = foto.OpenReadStream();
            var result = await service.ActualizarFotoAsync(id, stream, foto.FileName, ct);
            return Results.Ok(new ApiResponse<ClienteResponseDto>(true, "Foto actualizada.", result));
        })
        .DisableAntiforgery()
        .WithSummary("Subir foto del cliente");

        // POST /api/clientes/{id}/vivienda
        group.MapPost("/{id:guid}/vivienda", async (
            Guid id,
            CrearViviendaDto dto,
            IClienteAppService service,
            CancellationToken ct) =>
        {
            var result = await service.GuardarViviendaAsync(id, dto, ct);
            return Results.Ok(new ApiResponse<ViviendaResponseDto>(true, "Vivienda guardada.", result));
        })
        .WithSummary("Guardar vivienda del cliente");

        // POST /api/clientes/{id}/vivienda/foto
        group.MapPost("/{id:guid}/vivienda/foto", async (
            Guid id,
            IFormFile foto,
            IClienteAppService service,
            CancellationToken ct) =>
        {
            using var stream = foto.OpenReadStream();
            var result = await service.ActualizarFotoViviendaAsync(id, stream, foto.FileName, ct);
            return Results.Ok(new ApiResponse<ViviendaResponseDto>(true, "Foto de vivienda actualizada.", result));
        })
        .DisableAntiforgery()
        .WithSummary("Subir foto de vivienda");

        // POST /api/clientes/{id}/referencias
        group.MapPost("/{id:guid}/referencias", async (
            Guid id,
            CrearReferenciaDto dto,
            IClienteAppService service,
            CancellationToken ct) =>
        {
            var result = await service.AgregarReferenciaAsync(id, dto, ct);
            return Results.Ok(new ApiResponse<ReferenciaResponseDto>(true, "Referencia agregada.", result));
        })
        .WithSummary("Agregar referencia personal");

        // DELETE /api/clientes/referencias/{referenciaId}
        group.MapDelete("/referencias/{referenciaId:guid}", async (
            Guid referenciaId,
            IClienteAppService service,
            CancellationToken ct) =>
        {
            await service.EliminarReferenciaAsync(referenciaId, ct);
            return Results.Ok(new ApiResponse<object>(true, "Referencia eliminada.", null));
        })
        .WithSummary("Eliminar referencia personal");

        // POST /api/clientes/{id}/avales
        group.MapPost("/{id:guid}/avales", async (
            Guid id,
            CrearAvalDto dto,
            IClienteAppService service,
            CancellationToken ct) =>
        {
            var result = await service.AgregarAvalAsync(id, dto, ct);
            return Results.Ok(new ApiResponse<AvalResponseDto>(true, "Aval agregado.", result));
        })
        .WithSummary("Agregar aval");

        // POST /api/clientes/{id}/garantias
        group.MapPost("/{id:guid}/garantias", async (
            Guid id,
            CrearGarantiaDto dto,
            IClienteAppService service,
            CancellationToken ct) =>
        {
            var result = await service.AgregarGarantiaAsync(id, dto, ct);
            return Results.Ok(new ApiResponse<GarantiaResponseDto>(true, "Garantía agregada.", result));
        })
        .WithSummary("Agregar garantía");
    }
}