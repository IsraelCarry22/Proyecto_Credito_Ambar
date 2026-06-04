using System.Collections.Concurrent;
using System.Net;
using System.Text.Json;

namespace CreditoAmbar.API.Middleware;

/// <summary>
/// Middleware que detecta el header Idempotency-Key en POST/PUT
/// y devuelve la respuesta cacheada si la misma key ya fue procesada.
/// En producción, reemplazar el diccionario en memoria por Redis o BD.
/// </summary>
public class IdempotencyMiddleware(RequestDelegate next)
{
    // Cache en memoria — reemplazar con Redis en producción
    private static readonly ConcurrentDictionary<string, (int StatusCode, string Body)> _cache = new();

    public async Task InvokeAsync(HttpContext context)
    {
        // Solo aplica a POST y PUT
        if (context.Request.Method is not ("POST" or "PUT"))
        {
            await next(context);
            return;
        }

        // Si no trae el header, continúa normal
        if (!context.Request.Headers.TryGetValue("Idempotency-Key", out var key)
            || string.IsNullOrWhiteSpace(key))
        {
            await next(context);
            return;
        }

        var idempotencyKey = key.ToString();

        // Si ya existe la respuesta en caché, devolverla directamente
        if (_cache.TryGetValue(idempotencyKey, out var cached))
        {
            context.Response.StatusCode = cached.StatusCode;
            context.Response.ContentType = "application/json";
            context.Response.Headers["X-Idempotency-Replayed"] = "true";
            await context.Response.WriteAsync(cached.Body);
            return;
        }

        // Interceptar la respuesta para guardarla en caché
        var originalBody = context.Response.Body;
        using var memoryStream = new MemoryStream();
        context.Response.Body = memoryStream;

        await next(context);

        memoryStream.Seek(0, SeekOrigin.Begin);
        var responseBody = await new StreamReader(memoryStream).ReadToEndAsync();

        // Guardar en caché solo respuestas exitosas
        if (context.Response.StatusCode is >= 200 and < 300)
        {
            _cache.TryAdd(idempotencyKey, (context.Response.StatusCode, responseBody));
        }

        memoryStream.Seek(0, SeekOrigin.Begin);
        await memoryStream.CopyToAsync(originalBody);
        context.Response.Body = originalBody;
    }
}