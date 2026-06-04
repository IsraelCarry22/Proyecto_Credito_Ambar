using CreditoAmbar.Application.DTOs.Auth;
using CreditoAmbar.Application.Interfaces;
using CreditoAmbar.Domain.Interfaces;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;

namespace CreditoAmbar.Infrastructure.Servicess;

public class AuthService(
    IUnitOfWork uow,
    IConfiguration configuration) : IAuthService
{
    private static readonly Dictionary<string, (Guid EmpleadoId, DateTime Expiracion)> _refreshTokens = [];

    public async Task<LoginResponseDto> LoginAsync(
        LoginRequestDto request, CancellationToken ct = default)
    {
        var empleados = await uow.Empleados.FindAsync(
            e => e.Email == request.Email && e.Activo, ct);

        var empleado = empleados.FirstOrDefault()
            ?? throw new UnauthorizedAccessException("Credenciales incorrectas.");

        var hashToVerify = empleado.PasswordHash.Replace("$2a$", "$2b$");
        if (!BCrypt.Net.BCrypt.Verify(request.Password, hashToVerify))
            throw new UnauthorizedAccessException("Credenciales incorrectas.");

        var token = GenerarJwt(empleado.Id, empleado.Email, empleado.Cargo);
        var refreshToken = GenerarRefreshToken();

        var diasExpiracion = int.Parse(
            configuration["Jwt:RefreshTokenExpirationDays"] ?? "7");
        _refreshTokens[refreshToken] = (empleado.Id, DateTime.UtcNow.AddDays(diasExpiracion));

        var minutosExpiracion = int.Parse(
            configuration["Jwt:ExpirationMinutes"] ?? "480");

        return new LoginResponseDto(
            Token: token,
            RefreshToken: refreshToken,
            Expiracion: DateTime.UtcNow.AddMinutes(minutosExpiracion),
            NombreCompleto: $"{empleado.Nombre} {empleado.ApellidoPaterno}",
            Cargo: empleado.Cargo
        );
    }

    public async Task<LoginResponseDto> RefreshTokenAsync(
        string refreshToken, CancellationToken ct = default)
    {
        if (!_refreshTokens.TryGetValue(refreshToken, out var data))
            throw new UnauthorizedAccessException("Refresh token inválido.");

        if (data.Expiracion < DateTime.UtcNow)
        {
            _refreshTokens.Remove(refreshToken);
            throw new UnauthorizedAccessException("Refresh token expirado.");
        }

        var empleado = await uow.Empleados.GetByIdAsync(data.EmpleadoId, ct)
            ?? throw new UnauthorizedAccessException("Empleado no encontrado.");

        _refreshTokens.Remove(refreshToken);
        var nuevoRefreshToken = GenerarRefreshToken();
        var diasExpiracion = int.Parse(
            configuration["Jwt:RefreshTokenExpirationDays"] ?? "7");
        _refreshTokens[nuevoRefreshToken] = (empleado.Id, DateTime.UtcNow.AddDays(diasExpiracion));

        var minutosExpiracion = int.Parse(
            configuration["Jwt:ExpirationMinutes"] ?? "480");

        var token = GenerarJwt(empleado.Id, empleado.Email, empleado.Cargo);

        return new LoginResponseDto(
            Token: token,
            RefreshToken: nuevoRefreshToken,
            Expiracion: DateTime.UtcNow.AddMinutes(minutosExpiracion),
            NombreCompleto: $"{empleado.Nombre} {empleado.ApellidoPaterno}",
            Cargo: empleado.Cargo
        );
    }

    public Task RevocarTokenAsync(string refreshToken, CancellationToken ct = default)
    {
        _refreshTokens.Remove(refreshToken);
        return Task.CompletedTask;
    }

    private string GenerarJwt(Guid empleadoId, string email, string cargo)
    {
        var key = configuration["Jwt:Key"]
            ?? throw new InvalidOperationException("JWT Key no configurada.");
        var issuer = configuration["Jwt:Issuer"];
        var audience = configuration["Jwt:Audience"];
        var minutos = int.Parse(configuration["Jwt:ExpirationMinutes"] ?? "480");

        var claims = new[]
        {
            new Claim(ClaimTypes.NameIdentifier, empleadoId.ToString()),
            new Claim(ClaimTypes.Email,          email),
            new Claim(ClaimTypes.Role,           cargo),
            new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
            new Claim(JwtRegisteredClaimNames.Iat,
                DateTimeOffset.UtcNow.ToUnixTimeSeconds().ToString(),
                ClaimValueTypes.Integer64)
        };

        var signingKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(key));
        var credentials = new SigningCredentials(signingKey, SecurityAlgorithms.HmacSha256);

        var token = new JwtSecurityToken(
            issuer: issuer,
            audience: audience,
            claims: claims,
            expires: DateTime.UtcNow.AddMinutes(minutos),
            signingCredentials: credentials
        );

        return new JwtSecurityTokenHandler().WriteToken(token);
    }

    private static string GenerarRefreshToken()
    {
        var bytes = new byte[64];
        using var rng = RandomNumberGenerator.Create();
        rng.GetBytes(bytes);
        return Convert.ToBase64String(bytes);
    }
}