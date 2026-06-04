namespace CreditoAmbar.Application.DTOs.Common;

/// <summary>
/// Respuesta estándar para todos los endpoints.
/// </summary>
public record ApiResponse<T>(
    bool Success,
    string Message,
    T? Data,
    List<string>? Errors = null
);

/// <summary>
/// Respuesta paginada.
/// </summary>
public record PagedResponse<T>(
    bool Success,
    string Message,
    IEnumerable<T> Data,
    int TotalRegistros,
    int Pagina,
    int TamanoPagina,
    int TotalPaginas
);

/// <summary>
/// Parámetros de paginación comunes.
/// </summary>
public record PaginacionDto(
    int Pagina = 1,
    int TamanoPagina = 20,
    string? Busqueda = null,
    string? OrdenarPor = null,
    bool Descendente = false
);