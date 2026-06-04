using CreditoAmbar.Application.DTOs.Common;
using CreditoAmbar.Application.DTOs.Creditos;
using CreditoAmbar.Application.DTOs.Pagos;

namespace CreditoAmbar.Application.Interfaces;

public interface ICreditoAppService
{
    Task<PagedResponse<CreditoResumenDto>> ObtenerTodosAsync(PaginacionDto paginacion, CancellationToken ct = default);
    Task<CreditoResponseDto?> ObtenerPorIdAsync(Guid id, CancellationToken ct = default);
    Task<CreditoResponseDto> CrearDesdeAprobacionAsync(Guid solicitudId, Guid empleadoId, CancellationToken ct = default);
    Task<PagoRealizadoResponseDto> RegistrarPagoAsync(RegistrarPagoDto dto, Guid empleadoId, CancellationToken ct = default);
    Task RegistrarPagoFallidoAsync(PagoFallidoDto dto, Guid empleadoId, CancellationToken ct = default);
    Task<CreditoResponseDto> RenovarAsync(Guid creditoId, Guid empleadoId, CancellationToken ct = default);
    Task<IEnumerable<PagoProgramadoResponseDto>> ObtenerCobrosHoyAsync(CancellationToken ct = default);
}