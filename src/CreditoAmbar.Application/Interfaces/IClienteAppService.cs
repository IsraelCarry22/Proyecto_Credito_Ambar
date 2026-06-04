using CreditoAmbar.Application.DTOs.Avales;
using CreditoAmbar.Application.DTOs.Clientes;
using CreditoAmbar.Application.DTOs.Common;
using CreditoAmbar.Application.DTOs.Garantias;
using CreditoAmbar.Application.DTOs.Referencias;
using CreditoAmbar.Application.DTOs.Viviendas;

namespace CreditoAmbar.Application.Interfaces;

public interface IClienteAppService
{
    Task<PagedResponse<ClienteResponseDto>> ObtenerTodosAsync(PaginacionDto paginacion, CancellationToken ct = default);
    Task<ClienteResponseDto?> ObtenerPorIdAsync(Guid id, CancellationToken ct = default);
    Task<ClienteResponseDto> CrearAsync(CrearClienteDto dto, Guid empleadoId, CancellationToken ct = default);
    Task<ClienteResponseDto> ActualizarAsync(Guid id, ActualizarClienteDto dto, CancellationToken ct = default);
    Task<ClienteResponseDto> ActualizarFotoAsync(Guid id, Stream foto, string nombreArchivo, CancellationToken ct = default);

    // Vivienda
    Task<ViviendaResponseDto> GuardarViviendaAsync(Guid clienteId, CrearViviendaDto dto, CancellationToken ct = default);
    Task<ViviendaResponseDto> ActualizarFotoViviendaAsync(Guid clienteId, Stream foto, string nombreArchivo, CancellationToken ct = default);

    // Referencias
    Task<ReferenciaResponseDto> AgregarReferenciaAsync(Guid clienteId, CrearReferenciaDto dto, CancellationToken ct = default);
    Task EliminarReferenciaAsync(Guid referenciaId, CancellationToken ct = default);

    // Avales
    Task<AvalResponseDto> AgregarAvalAsync(Guid clienteId, CrearAvalDto dto, CancellationToken ct = default);
    Task EliminarAvalAsync(Guid avalId, CancellationToken ct = default);

    // Garantías
    Task<GarantiaResponseDto> AgregarGarantiaAsync(Guid clienteId, CrearGarantiaDto dto, CancellationToken ct = default);
    Task EliminarGarantiaAsync(Guid garantiaId, CancellationToken ct = default);
}