namespace CreditoAmbar.Application.DTOs.Auth;

public record LoginRequestDto(
    string Email,
    string Password
);

public record LoginResponseDto(
    string Token,
    string RefreshToken,
    DateTime Expiracion,
    string NombreCompleto,
    string Cargo
);

public record RefreshTokenRequestDto(
    string RefreshToken
);