using CreditoAmbar.API.Endpoints;
using CreditoAmbar.API.Extensions;
using CreditoAmbar.API.Middleware;
using CreditoAmbar.Application.Extensions;
using CreditoAmbar.Infrastructure.Extensions;
using Scalar.AspNetCore;
using Serilog;

// ---------------------------------------------------------------
//  CONFIGURACIÓN DE SERILOG (antes de construir el host)
// ---------------------------------------------------------------
Log.Logger = new LoggerConfiguration()
    .WriteTo.Console()
    .CreateBootstrapLogger();

try
{
    Log.Information("Iniciando Crédito Ámbar API...");

    var builder = WebApplication.CreateBuilder(args);

    // ---------------------------------------------------------------
    //  SERILOG
    // ---------------------------------------------------------------
    builder.Host.UseSerilog((ctx, services, config) =>
        config.ReadFrom.Configuration(ctx.Configuration)
              .ReadFrom.Services(services)
              .Enrich.FromLogContext());

    // ---------------------------------------------------------------
    //  SERVICIOS
    // ---------------------------------------------------------------

    // Infrastructure: DbContext + UnitOfWork
    builder.Services.AddInfrastructure(builder.Configuration);

    // Application: validadores
    builder.Services.AddApplication();

    // JWT
    builder.Services.AddJwtAuthentication(builder.Configuration);

    // CORS
    builder.Services.AddCors(options =>
        options.AddPolicy("CreditoAmbarPolicy", policy =>
            policy.AllowAnyOrigin()
                  .AllowAnyMethod()
                  .AllowAnyHeader()));

    // OpenAPI (Scalar)
    builder.Services.AddOpenApi();

    // Soporte para upload de archivos
    builder.Services.AddAntiforgery();

    // ---------------------------------------------------------------
    //  BUILD
    // ---------------------------------------------------------------
    var app = builder.Build();

    // ---------------------------------------------------------------
    //  PIPELINE DE MIDDLEWARES
    //  El orden importa — de afuera hacia adentro
    // ---------------------------------------------------------------

    // 1. Logging de cada request
    app.UseMiddleware<RequestLoggingMiddleware>();

    // 2. Manejo global de excepciones
    app.UseMiddleware<ExceptionMiddleware>();

    // 3. Idempotencia para POST/PUT
    app.UseMiddleware<IdempotencyMiddleware>();

    // 4. CORS
    app.UseCors("CreditoAmbarPolicy");

    // 5. HTTPS redirect
    app.UseHttpsRedirection();

    // 6. Archivos estáticos (fotos subidas)
    app.UseStaticFiles();

    // 7. Autenticación y autorización
    app.UseAuthentication();
    app.UseAuthorization();

    // 8. Documentación Scalar (solo en desarrollo)
    if (app.Environment.IsDevelopment())
    {
        app.MapOpenApi();
        app.MapScalarApiReference(options =>
        {
            options.Title = "Crédito Ámbar API";
            options.Theme = Scalar.AspNetCore.ScalarTheme.Default;
        });
    }

    // ---------------------------------------------------------------
    //  ENDPOINTS
    // ---------------------------------------------------------------
    app.MapAuthEndpoints();
    app.MapClienteEndpoints();
    app.MapSolicitudEndpoints();
    app.MapCreditoEndpoints();

    // Health check básico
    app.MapGet("/health", () => Results.Ok(new { status = "healthy", timestamp = DateTime.UtcNow }))
       .AllowAnonymous()
       .WithTags("Sistema");

    app.MapGet("/hash/{password}", (string password) =>
        Results.Ok(new { hash = BCrypt.Net.BCrypt.HashPassword(password) })
    ).AllowAnonymous();

    // ---------------------------------------------------------------
    //  EJECUTAR
    // ---------------------------------------------------------------
    app.Run();
}
catch (Exception ex)
{
    Log.Fatal(ex, "La aplicación terminó inesperadamente.");
}
finally
{
    Log.CloseAndFlush();
}