namespace CreditoAmbar.Web.DTOs;

public record LoginRequestDto(string Email, string Password);

public record LoginResponseDto(
    string Token,
    string RefreshToken,
    DateTime Expiracion,
    string NombreCompleto,
    string Cargo
);

public record ApiResponse<T>(
    bool Success,
    string Message,
    T? Data,
    List<string>? Errors
);

public record PagedResponse<T>(
    bool Success,
    string Message,
    IEnumerable<T> Data,
    int TotalRegistros,
    int Pagina,
    int TamanoPagina,
    int TotalPaginas
);