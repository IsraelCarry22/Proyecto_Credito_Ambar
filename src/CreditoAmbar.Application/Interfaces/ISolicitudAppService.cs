using CreditoAmbar.Application.DTOs.Common;
using CreditoAmbar.Application.DTOs.Solicitudes;

namespace CreditoAmbar.Application.Interfaces;

public interface ISolicitudAppService
{
    Task<PagedResponse<SolicitudResponseDto>> ObtenerTodasAsync(PaginacionDto paginacion, CancellationToken ct = default);
    Task<SolicitudResponseDto?> ObtenerPorIdAsync(Guid id, CancellationToken ct = default);
    Task<SolicitudResponseDto> CrearAsync(CrearSolicitudDto dto, Guid empleadoId, string idempotencyKey, CancellationToken ct = default);
    Task<SolicitudResponseDto> ResolverAsync(Guid id, ResolverSolicitudDto dto, Guid empleadoId, CancellationToken ct = default);
}