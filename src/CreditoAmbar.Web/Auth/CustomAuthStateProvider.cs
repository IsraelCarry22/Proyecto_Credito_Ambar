using Blazored.LocalStorage;
using Microsoft.AspNetCore.Components.Authorization;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;

namespace CreditoAmbar.Web.Auth;

public class CustomAuthStateProvider(ILocalStorageService localStorage)
    : AuthenticationStateProvider
{
    private const string TokenKey = "authToken";
    private readonly JwtSecurityTokenHandler _handler = new();

    public override async Task<AuthenticationState> GetAuthenticationStateAsync()
    {
        try
        {
            var token = await localStorage.GetItemAsStringAsync(TokenKey);

            if (string.IsNullOrWhiteSpace(token))
                return Anonimo();

            var jwt = _handler.ReadJwtToken(token);

            if (jwt.ValidTo < DateTime.UtcNow)
            {
                await localStorage.RemoveItemAsync(TokenKey);
                return Anonimo();
            }

            var identity = new ClaimsIdentity(jwt.Claims, "jwt");
            var user = new ClaimsPrincipal(identity);
            return new AuthenticationState(user);
        }
        catch
        {
            return Anonimo();
        }
    }

    public async Task MarcarComoAutenticado(string token)
    {
        await localStorage.SetItemAsStringAsync(TokenKey, token);
        var jwt = _handler.ReadJwtToken(token);
        var identity = new ClaimsIdentity(jwt.Claims, "jwt");
        var user = new ClaimsPrincipal(identity);
        NotifyAuthenticationStateChanged(
            Task.FromResult(new AuthenticationState(user)));
    }

    public async Task MarcarComoDesautenticado()
    {
        await localStorage.RemoveItemAsync(TokenKey);
        NotifyAuthenticationStateChanged(
            Task.FromResult(Anonimo()));
    }

    public async Task<string?> ObtenerTokenAsync()
        => await localStorage.GetItemAsStringAsync(TokenKey);

    private static AuthenticationState Anonimo()
        => new(new ClaimsPrincipal(new ClaimsIdentity()));
}