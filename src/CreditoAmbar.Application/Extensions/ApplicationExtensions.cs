using CreditoAmbar.Application.Interfaces;
using CreditoAmbar.Application.Services;
using CreditoAmbar.Application.Validators;
using FluentValidation;
using Microsoft.Extensions.DependencyInjection;

namespace CreditoAmbar.Application.Extensions;

public static class ApplicationExtensions
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        // Validadores
        services.AddValidatorsFromAssemblyContaining<LoginRequestValidator>();

        // Servicios de aplicación
        services.AddScoped<IClienteAppService, ClienteAppService>();
        services.AddScoped<ISolicitudAppService, SolicitudAppService>();
        services.AddScoped<ICreditoAppService, CreditoAppService>();

        return services;
    }
}