using CreditoAmbar.Application.DTOs.Common;
using System.Net;
using System.Text.Json;

namespace CreditoAmbar.API.Middleware;

public class ExceptionMiddleware(
    RequestDelegate next,
    ILogger<ExceptionMiddleware> logger)
{
    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await next(context);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error no controlado: {Message}", ex.Message);
            await ManejarExcepcionAsync(context, ex);
        }
    }

    private static async Task ManejarExcepcionAsync(HttpContext context, Exception ex)
    {
        context.Response.ContentType = "application/json";

        var (statusCode, mensaje) = ex switch
        {
            ArgumentNullException => (HttpStatusCode.BadRequest, "Datos inválidos."),
            ArgumentException => (HttpStatusCode.BadRequest, ex.Message),
            InvalidOperationException => (HttpStatusCode.BadRequest, ex.Message),
            KeyNotFoundException => (HttpStatusCode.NotFound, ex.Message),
            UnauthorizedAccessException => (HttpStatusCode.Unauthorized, "No autorizado."),
            _ => (HttpStatusCode.InternalServerError, "Ocurrió un error interno. Intenta de nuevo.")
        };

        context.Response.StatusCode = (int)statusCode;

        var respuesta = new ApiResponse<object>(
            Success: false,
            Message: mensaje,
            Data: null,
            Errors: [ex.Message]
        );

        var json = JsonSerializer.Serialize(respuesta, new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase
        });

        await context.Response.WriteAsync(json);
    }
}