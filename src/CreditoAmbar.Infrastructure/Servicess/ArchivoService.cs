using CreditoAmbar.Domain.Interfaces;
using Microsoft.Extensions.Configuration;

namespace CreditoAmbar.Infrastructure.Servicess;

public class ArchivoService(IConfiguration configuration) : IArchivoService
{
    private readonly string _rutaBase = configuration["Archivos:RutaBase"] ?? "wwwroot/uploads";
    private readonly string _urlBase = configuration["Archivos:UrlBase"] ?? "/uploads";

    public async Task<string> GuardarFotoAsync(
        Stream archivo, string nombreArchivo, string carpeta)
    {
        // Crear carpeta si no existe
        var rutaCarpeta = Path.Combine(_rutaBase, carpeta);
        Directory.CreateDirectory(rutaCarpeta);

        // Nombre único para evitar colisiones
        var extension = Path.GetExtension(nombreArchivo).ToLowerInvariant();
        var nombreUnico = $"{Guid.NewGuid()}{extension}";
        var rutaCompleta = Path.Combine(rutaCarpeta, nombreUnico);

        // Guardar archivo
        await using var fileStream = File.Create(rutaCompleta);
        await archivo.CopyToAsync(fileStream);

        // Retornar URL relativa
        return $"{_urlBase}/{carpeta}/{nombreUnico}";
    }

    public Task EliminarFotoAsync(string url)
    {
        if (string.IsNullOrWhiteSpace(url))
            return Task.CompletedTask;

        // Convertir URL relativa a ruta física
        var rutaRelativa = url.Replace(_urlBase, _rutaBase)
                              .Replace('/', Path.DirectorySeparatorChar);

        if (File.Exists(rutaRelativa))
            File.Delete(rutaRelativa);

        return Task.CompletedTask;
    }
}