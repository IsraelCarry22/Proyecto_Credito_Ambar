using Blazored.LocalStorage;
using CreditoAmbar.Web;
using CreditoAmbar.Web.Auth;
using CreditoAmbar.Web.Services;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using MudBlazor.Services;

var builder = WebAssemblyHostBuilder.CreateDefault(args);

builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

// URL base de la API
builder.Services.AddScoped(sp => new HttpClient
{
    BaseAddress = new Uri("http://localhost:5162")
});

// LocalStorage para guardar el JWT
builder.Services.AddBlazoredLocalStorage();

// MudBlazor — componentes UI
builder.Services.AddMudServices();

// Autenticación
builder.Services.AddAuthorizationCore();
builder.Services.AddScoped<CustomAuthStateProvider>();
builder.Services.AddScoped<AuthenticationStateProvider>(
    sp => sp.GetRequiredService<CustomAuthStateProvider>());

// Servicio HTTP
builder.Services.AddScoped<ApiService>();

await builder.Build().RunAsync();