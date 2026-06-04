using CreditoAmbar.Application.DTOs.Auth;

namespace CreditoAmbar.Application.Interfaces;

public interface IAuthService
{
    Task<LoginResponseDto> LoginAsync(LoginRequestDto request, CancellationToken ct = default);
    Task<LoginResponseDto> RefreshTokenAsync(string refreshToken, CancellationToken ct = default);
    Task RevocarTokenAsync(string refreshToken, CancellationToken ct = default);
}