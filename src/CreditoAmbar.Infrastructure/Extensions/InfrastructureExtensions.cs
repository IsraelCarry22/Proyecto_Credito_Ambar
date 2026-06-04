using CreditoAmbar.Application.Interfaces;
using CreditoAmbar.Domain.Enums;
using CreditoAmbar.Domain.Interfaces;
using CreditoAmbar.Infrastructure.Persistence;
using CreditoAmbar.Infrastructure.Servicess;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace CreditoAmbar.Infrastructure.Extensions;

public static class InfrastructureExtensions
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        // DbContext con PostgreSQL
        services.AddDbContext<AppDbContext>(options =>
            options.UseNpgsql(
                configuration.GetConnectionString("DefaultConnection"),
                npgsql =>
                {
                    npgsql.MigrationsAssembly(typeof(AppDbContext).Assembly.FullName);
                    npgsql.MapEnum<EstadoSolicitud>("estado_solicitud");
                    npgsql.MapEnum<EstadoCredito>("estado_credito");
                    npgsql.MapEnum<EstadoPago>("estado_pago");
                    npgsql.MapEnum<TipoPago>("tipo_pago");
                    npgsql.MapEnum<EstadoGarantia>("estado_garantia");
                    npgsql.MapEnum<TipoGarantia>("tipo_garantia");
                    npgsql.MapEnum<MetodoPago>("metodo_pago");
                    npgsql.MapEnum<TipoVivienda>("tipo_vivienda");
                }
            )
        );

        // Unit of Work
        services.AddScoped<IUnitOfWork, UnitOfWork>();

        // Servicios de dominio
        services.AddScoped<ICreditoService, CreditoService>();

        // Servicios de aplicación
        services.AddScoped<IAuthService, AuthService>();
        services.AddScoped<IArchivoService, ArchivoService>();

        return services;
    }
}