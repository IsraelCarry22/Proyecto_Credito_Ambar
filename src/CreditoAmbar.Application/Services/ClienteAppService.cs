using CreditoAmbar.Application.DTOs.Avales;
using CreditoAmbar.Application.DTOs.Clientes;
using CreditoAmbar.Application.DTOs.Common;
using CreditoAmbar.Application.DTOs.Garantias;
using CreditoAmbar.Application.DTOs.Referencias;
using CreditoAmbar.Application.DTOs.Viviendas;
using CreditoAmbar.Application.Interfaces;
using CreditoAmbar.Domain.Entities;
using CreditoAmbar.Domain.Enums;
using CreditoAmbar.Domain.Interfaces;

namespace CreditoAmbar.Application.Services;

public class ClienteAppService(
    IUnitOfWork uow,
    IArchivoService archivoService) : IClienteAppService
{
    public async Task<PagedResponse<ClienteResponseDto>> ObtenerTodosAsync(
        PaginacionDto paginacion, CancellationToken ct = default)
    {
        var todos = await uow.Clientes.GetAllAsync(ct);

        if (!string.IsNullOrWhiteSpace(paginacion.Busqueda))
        {
            var busqueda = paginacion.Busqueda.ToLower();
            todos = todos.Where(c =>
                c.Nombre.ToLower().Contains(busqueda) ||
                c.ApellidoPaterno.ToLower().Contains(busqueda) ||
                (c.Curp != null && c.Curp.ToLower().Contains(busqueda)) ||
                c.TelefonoCelular.Contains(busqueda));
        }

        var total = todos.Count();
        var pagina = paginacion.Pagina <= 0 ? 1 : paginacion.Pagina;
        var tamano = paginacion.TamanoPagina <= 0 ? 20 : paginacion.TamanoPagina;
        var items = todos
            .Skip((pagina - 1) * tamano)
            .Take(tamano)
            .Select(MapToDto)
            .ToList();

        return new PagedResponse<ClienteResponseDto>(
            Success: true,
            Message: "OK",
            Data: items,
            TotalRegistros: total,
            Pagina: pagina,
            TamanoPagina: tamano,
            TotalPaginas: (int)Math.Ceiling(total / (double)tamano)
        );
    }

    public async Task<ClienteResponseDto?> ObtenerPorIdAsync(
        Guid id, CancellationToken ct = default)
    {
        var cliente = await uow.Clientes.GetByIdAsync(id, ct);
        return cliente is null ? null : MapToDto(cliente);
    }

    public async Task<ClienteResponseDto> CrearAsync(
        CrearClienteDto dto, Guid empleadoId, CancellationToken ct = default)
    {
        var cliente = new Cliente
        {
            EmpleadoRegistroId = empleadoId,
            Nombre = dto.Nombre,
            ApellidoPaterno = dto.ApellidoPaterno,
            ApellidoMaterno = dto.ApellidoMaterno,
            Curp = dto.Curp,
            Rfc = dto.Rfc,
            FechaNacimiento = dto.FechaNacimiento is not null
                ? DateOnly.Parse(dto.FechaNacimiento) : null,
            TelefonoCelular = dto.TelefonoCelular,
            TelefonoAdicional = dto.TelefonoAdicional,
            Email = dto.Email
        };

        await uow.Clientes.AddAsync(cliente, ct);
        await uow.SaveChangesAsync(ct);
        return MapToDto(cliente);
    }

    public async Task<ClienteResponseDto> ActualizarAsync(
        Guid id, ActualizarClienteDto dto, CancellationToken ct = default)
    {
        var cliente = await uow.Clientes.GetByIdAsync(id, ct)
            ?? throw new KeyNotFoundException("Cliente no encontrado.");

        cliente.Nombre = dto.Nombre;
        cliente.ApellidoPaterno = dto.ApellidoPaterno;
        cliente.ApellidoMaterno = dto.ApellidoMaterno;
        cliente.Curp = dto.Curp;
        cliente.Rfc = dto.Rfc;
        cliente.FechaNacimiento = dto.FechaNacimiento is not null
            ? DateOnly.Parse(dto.FechaNacimiento) : null;
        cliente.TelefonoCelular = dto.TelefonoCelular;
        cliente.TelefonoAdicional = dto.TelefonoAdicional;
        cliente.Email = dto.Email;

        await uow.Clientes.UpdateAsync(cliente, ct);
        await uow.SaveChangesAsync(ct);
        return MapToDto(cliente);
    }

    public async Task<ClienteResponseDto> ActualizarFotoAsync(
        Guid id, Stream foto, string nombreArchivo, CancellationToken ct = default)
    {
        var cliente = await uow.Clientes.GetByIdAsync(id, ct)
            ?? throw new KeyNotFoundException("Cliente no encontrado.");

        if (!string.IsNullOrWhiteSpace(cliente.FotoUrl))
            await archivoService.EliminarFotoAsync(cliente.FotoUrl);

        cliente.FotoUrl = await archivoService.GuardarFotoAsync(
            foto, nombreArchivo, "clientes");

        await uow.Clientes.UpdateAsync(cliente, ct);
        await uow.SaveChangesAsync(ct);
        return MapToDto(cliente);
    }

    public async Task<ViviendaResponseDto> GuardarViviendaAsync(
        Guid clienteId, CrearViviendaDto dto, CancellationToken ct = default)
    {
        var cliente = await uow.Clientes.GetByIdAsync(clienteId, ct)
            ?? throw new KeyNotFoundException("Cliente no encontrado.");

        var existentes = await uow.Viviendas.FindAsync(
            v => v.ClienteId == clienteId, ct);
        var vivienda = existentes.FirstOrDefault();

        if (vivienda is null)
        {
            vivienda = new Vivienda
            {
                ClienteId = clienteId,
                Tipo = Enum.Parse<TipoVivienda>(dto.Tipo, true),
                Calle = dto.Calle,
                NumeroExterior = dto.NumeroExterior,
                NumeroInterior = dto.NumeroInterior,
                Colonia = dto.Colonia,
                Municipio = dto.Municipio,
                Estado = dto.Estado,
                CodigoPostal = dto.CodigoPostal,
                Referencia = dto.Referencia,
                Latitud = dto.Latitud,
                Longitud = dto.Longitud
            };
            await uow.Viviendas.AddAsync(vivienda, ct);
        }
        else
        {
            vivienda.Tipo = Enum.Parse<TipoVivienda>(dto.Tipo, true);
            vivienda.Calle = dto.Calle;
            vivienda.NumeroExterior = dto.NumeroExterior;
            vivienda.NumeroInterior = dto.NumeroInterior;
            vivienda.Colonia = dto.Colonia;
            vivienda.Municipio = dto.Municipio;
            vivienda.Estado = dto.Estado;
            vivienda.CodigoPostal = dto.CodigoPostal;
            vivienda.Referencia = dto.Referencia;
            vivienda.Latitud = dto.Latitud;
            vivienda.Longitud = dto.Longitud;
            await uow.Viviendas.UpdateAsync(vivienda, ct);
        }

        await uow.SaveChangesAsync(ct);
        return MapViviendaToDto(vivienda);
    }

    public async Task<ViviendaResponseDto> ActualizarFotoViviendaAsync(
        Guid clienteId, Stream foto, string nombreArchivo, CancellationToken ct = default)
    {
        var existentes = await uow.Viviendas.FindAsync(
            v => v.ClienteId == clienteId, ct);
        var vivienda = existentes.FirstOrDefault()
            ?? throw new KeyNotFoundException("Vivienda no encontrada.");

        if (!string.IsNullOrWhiteSpace(vivienda.FotoUrl))
            await archivoService.EliminarFotoAsync(vivienda.FotoUrl);

        vivienda.FotoUrl = await archivoService.GuardarFotoAsync(
            foto, nombreArchivo, "viviendas");

        await uow.Viviendas.UpdateAsync(vivienda, ct);
        await uow.SaveChangesAsync(ct);
        return MapViviendaToDto(vivienda);
    }

    public async Task<ReferenciaResponseDto> AgregarReferenciaAsync(
        Guid clienteId, CrearReferenciaDto dto, CancellationToken ct = default)
    {
        _ = await uow.Clientes.GetByIdAsync(clienteId, ct)
            ?? throw new KeyNotFoundException("Cliente no encontrado.");

        var referencia = new ReferenciaPersonal
        {
            ClienteId = clienteId,
            NombreCompleto = dto.NombreCompleto,
            Parentesco = dto.Parentesco,
            Telefono = dto.Telefono,
            Direccion = dto.Direccion
        };

        await uow.Referencias.AddAsync(referencia, ct);
        await uow.SaveChangesAsync(ct);

        return new ReferenciaResponseDto(
            referencia.Id,
            referencia.NombreCompleto,
            referencia.Parentesco,
            referencia.Telefono,
            referencia.Direccion);
    }

    public async Task EliminarReferenciaAsync(
        Guid referenciaId, CancellationToken ct = default)
    {
        await uow.Referencias.DeleteAsync(referenciaId, ct);
        await uow.SaveChangesAsync(ct);
    }

    public async Task<AvalResponseDto> AgregarAvalAsync(
        Guid clienteId, CrearAvalDto dto, CancellationToken ct = default)
    {
        _ = await uow.Clientes.GetByIdAsync(clienteId, ct)
            ?? throw new KeyNotFoundException("Cliente no encontrado.");

        var aval = new Aval
        {
            ClienteId = clienteId,
            Nombre = dto.Nombre,
            ApellidoPaterno = dto.ApellidoPaterno,
            ApellidoMaterno = dto.ApellidoMaterno,
            Curp = dto.Curp,
            TelefonoCelular = dto.TelefonoCelular,
            TelefonoAdicional = dto.TelefonoAdicional,
            Direccion = dto.Direccion
        };

        await uow.Avales.AddAsync(aval, ct);
        await uow.SaveChangesAsync(ct);

        return new AvalResponseDto(
            aval.Id,
            aval.Nombre,
            aval.ApellidoPaterno,
            aval.ApellidoMaterno,
            $"{aval.Nombre} {aval.ApellidoPaterno}",
            aval.Curp,
            aval.TelefonoCelular,
            aval.TelefonoAdicional,
            aval.Direccion,
            aval.FotoUrl,
            aval.Activo);
    }

    public async Task EliminarAvalAsync(
        Guid avalId, CancellationToken ct = default)
    {
        await uow.Avales.DeleteAsync(avalId, ct);
        await uow.SaveChangesAsync(ct);
    }

    public async Task<GarantiaResponseDto> AgregarGarantiaAsync(
        Guid clienteId, CrearGarantiaDto dto, CancellationToken ct = default)
    {
        _ = await uow.Clientes.GetByIdAsync(clienteId, ct)
            ?? throw new KeyNotFoundException("Cliente no encontrado.");

        var garantia = new Garantia
        {
            ClienteId = clienteId,
            Descripcion = dto.Descripcion,
            Tipo = Enum.Parse<TipoGarantia>(dto.Tipo, true),
            ValorEstimado = dto.ValorEstimado,
            Marca = dto.Marca,
            Modelo = dto.Modelo,
            NumeroSerie = dto.NumeroSerie,
            Observaciones = dto.Observaciones
        };

        await uow.Garantias.AddAsync(garantia, ct);
        await uow.SaveChangesAsync(ct);

        return new GarantiaResponseDto(
            garantia.Id,
            garantia.Descripcion,
            garantia.Tipo.ToString(),
            garantia.ValorEstimado,
            garantia.Marca,
            garantia.Modelo,
            garantia.NumeroSerie,
            garantia.FotoUrl,
            garantia.Estado.ToString(),
            garantia.Observaciones);
    }

    public async Task EliminarGarantiaAsync(
        Guid garantiaId, CancellationToken ct = default)
    {
        await uow.Garantias.DeleteAsync(garantiaId, ct);
        await uow.SaveChangesAsync(ct);
    }

    // ---------------------------------------------------------------
    //  MAPPERS
    // ---------------------------------------------------------------
    private static ClienteResponseDto MapToDto(Cliente c) => new(
        c.Id,
        c.Nombre,
        c.ApellidoPaterno,
        c.ApellidoMaterno,
        $"{c.Nombre} {c.ApellidoPaterno} {c.ApellidoMaterno}".Trim(),
        c.Curp,
        c.Rfc,
        c.FechaNacimiento?.ToString("yyyy-MM-dd"),
        c.TelefonoCelular,
        c.TelefonoAdicional,
        c.Email,
        c.FotoUrl,
        c.Activo,
        c.EsClienteCumplido,
        c.TotalCreditos,
        c.Vivienda is null ? null : MapViviendaToDto(c.Vivienda),
        c.Garantias?.Select(g => new GarantiaResponseDto(
            g.Id, g.Descripcion, g.Tipo.ToString(), g.ValorEstimado,
            g.Marca, g.Modelo, g.NumeroSerie, g.FotoUrl,
            g.Estado.ToString(), g.Observaciones)).ToList(),
        c.Avales?.Select(a => new AvalResponseDto(
            a.Id, a.Nombre, a.ApellidoPaterno, a.ApellidoMaterno,
            $"{a.Nombre} {a.ApellidoPaterno}".Trim(),
            a.Curp, a.TelefonoCelular, a.TelefonoAdicional,
            a.Direccion, a.FotoUrl, a.Activo)).ToList()
    );
    private static ViviendaResponseDto MapViviendaToDto(Vivienda v) => new(
        v.Id,
        v.Tipo.ToString(),
        v.Calle,
        v.NumeroExterior,
        v.NumeroInterior,
        v.Colonia,
        v.Municipio,
        v.Estado,
        v.CodigoPostal,
        v.Referencia,
        v.Latitud,
        v.Longitud,
        v.FotoUrl);
}