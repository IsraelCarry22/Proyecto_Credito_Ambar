using CreditoAmbar.Application.DTOs.Auth;
using CreditoAmbar.Application.DTOs.Common;
using CreditoAmbar.Application.Interfaces;
using FluentValidation;

namespace CreditoAmbar.API.Endpoints;

public static class AuthEndpoints
{
    public static void MapAuthEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/auth").WithTags("Autenticación");

        group.MapPost("/login", async (
            LoginRequestDto dto,
            IAuthService authService,
            IValidator<LoginRequestDto> validator,
            CancellationToken ct) =>
        {
            var validation = await validator.ValidateAsync(dto, ct);
            if (!validation.IsValid)
                return Results.BadRequest(new ApiResponse<object>(
                    false, "Datos inválidos.", null,
                    validation.Errors.Select(e => e.ErrorMessage).ToList()));

            var result = await authService.LoginAsync(dto, ct);
            return Results.Ok(new ApiResponse<LoginResponseDto>(
                true, "Login exitoso.", result));
        })
        .AllowAnonymous()
        .WithSummary("Iniciar sesión");

        group.MapPost("/refresh", async (
            RefreshTokenRequestDto dto,
            IAuthService authService,
            CancellationToken ct) =>
        {
            var result = await authService.RefreshTokenAsync(dto.RefreshToken, ct);
            return Results.Ok(new ApiResponse<LoginResponseDto>(
                true, "Token renovado.", result));
        })
        .AllowAnonymous()
        .WithSummary("Renovar token JWT");

        group.MapPost("/revocar", async (
            RefreshTokenRequestDto dto,
            IAuthService authService,
            CancellationToken ct) =>
        {
            await authService.RevocarTokenAsync(dto.RefreshToken, ct);
            return Results.Ok(new ApiResponse<object>(
                true, "Token revocado.", null));
        })
        .RequireAuthorization()
        .WithSummary("Revocar refresh token");
    }
}