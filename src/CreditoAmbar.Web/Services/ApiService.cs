using CreditoAmbar.Web.Auth;
using CreditoAmbar.Web.DTOs;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;

namespace CreditoAmbar.Web.Services;

public class ApiService(
    HttpClient http,
    CustomAuthStateProvider authProvider)
{
    private readonly JsonSerializerOptions _json = new()
    {
        PropertyNameCaseInsensitive = true
    };

    // ---------------------------------------------------------------
    //  AUTH
    // ---------------------------------------------------------------
    public async Task<ApiResponse<LoginResponseDto>?> LoginAsync(LoginRequestDto dto)
    {
        var response = await http.PostAsJsonAsync("/api/auth/login", dto);
        return await response.Content.ReadFromJsonAsync<ApiResponse<LoginResponseDto>>(_json);
    }

    // ---------------------------------------------------------------
    //  Agrega el token JWT a cada request autenticado
    // ---------------------------------------------------------------
    private async Task AgregarTokenAsync()
    {
        var token = await authProvider.ObtenerTokenAsync();
        if (!string.IsNullOrWhiteSpace(token))
            http.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Bearer", token);
    }

    // ---------------------------------------------------------------
    //  CLIENTES
    // ---------------------------------------------------------------
    public async Task<PagedResponse<ClienteResponseDto>?> ObtenerClientesAsync(
        int pagina = 1, int tamano = 20, string? busqueda = null)
    {
        await AgregarTokenAsync();
        var url = $"/api/clientes?pagina={pagina}&tamanoPagina={tamano}";
        if (!string.IsNullOrWhiteSpace(busqueda))
            url += $"&busqueda={Uri.EscapeDataString(busqueda)}";
        return await http.GetFromJsonAsync<PagedResponse<ClienteResponseDto>>(url, _json);
    }

    public async Task<ApiResponse<ClienteResponseDto>?> ObtenerClienteAsync(Guid id)
    {
        await AgregarTokenAsync();
        return await http.GetFromJsonAsync<ApiResponse<ClienteResponseDto>>(
            $"/api/clientes/{id}", _json);
    }

    public async Task<ApiResponse<ClienteResponseDto>?> CrearClienteAsync(CrearClienteDto dto)
    {
        await AgregarTokenAsync();
        var response = await http.PostAsJsonAsync("/api/clientes", dto);
        return await response.Content.ReadFromJsonAsync<ApiResponse<ClienteResponseDto>>(_json);
    }

    public async Task<ApiResponse<ViviendaResponseDto>?> GuardarViviendaAsync(
        Guid clienteId, CrearViviendaDto dto)
    {
        await AgregarTokenAsync();
        var response = await http.PostAsJsonAsync($"/api/clientes/{clienteId}/vivienda", dto);
        return await response.Content.ReadFromJsonAsync<ApiResponse<ViviendaResponseDto>>(_json);
    }

    // ---------------------------------------------------------------
    //  CRÉDITOS
    // ---------------------------------------------------------------
    public async Task<PagedResponse<CreditoResumenDto>?> ObtenerCreditosAsync(
        int pagina = 1, int tamano = 20)
    {
        await AgregarTokenAsync();
        return await http.GetFromJsonAsync<PagedResponse<CreditoResumenDto>>(
            $"/api/creditos?pagina={pagina}&tamanoPagina={tamano}", _json);
    }

    public async Task<ApiResponse<CreditoResponseDto>?> ObtenerCreditoAsync(Guid id)
    {
        await AgregarTokenAsync();
        return await http.GetFromJsonAsync<ApiResponse<CreditoResponseDto>>(
            $"/api/creditos/{id}", _json);
    }

    public async Task<ApiResponse<IEnumerable<PagoProgramadoDto>>?> ObtenerCobrosHoyAsync()
    {
        await AgregarTokenAsync();
        return await http.GetFromJsonAsync<ApiResponse<IEnumerable<PagoProgramadoDto>>>(
            "/api/creditos/cobros-hoy", _json);
    }

    public async Task<ApiResponse<PagoRealizadoDto>?> RegistrarPagoAsync(RegistrarPagoDto dto)
    {
        await AgregarTokenAsync();
        var response = await http.PostAsJsonAsync("/api/creditos/pagos", dto);
        return await response.Content.ReadFromJsonAsync<ApiResponse<PagoRealizadoDto>>(_json);
    }

    // ---------------------------------------------------------------
    //  SOLICITUDES
    // ---------------------------------------------------------------
    public async Task<PagedResponse<SolicitudResponseDto>?> ObtenerSolicitudesAsync(
        int pagina = 1, int tamano = 20)
    {
        await AgregarTokenAsync();
        return await http.GetFromJsonAsync<PagedResponse<SolicitudResponseDto>>(
            $"/api/solicitudes?pagina={pagina}&tamanoPagina={tamano}", _json);
    }

    public async Task<ApiResponse<SolicitudResponseDto>?> CrearSolicitudAsync(
        CrearSolicitudDto dto)
    {
        await AgregarTokenAsync();
        var idempotencyKey = Guid.NewGuid().ToString();
        http.DefaultRequestHeaders.Remove("Idempotency-Key");
        http.DefaultRequestHeaders.Add("Idempotency-Key", idempotencyKey);
        var response = await http.PostAsJsonAsync("/api/solicitudes", dto);
        return await response.Content
            .ReadFromJsonAsync<ApiResponse<SolicitudResponseDto>>(_json);
    }

    public async Task<ApiResponse<SolicitudResponseDto>?> ObtenerSolicitudAsync(Guid id)
    {
        await AgregarTokenAsync();
        return await http.GetFromJsonAsync<ApiResponse<SolicitudResponseDto>>(
            $"/api/solicitudes/{id}", _json);
    }

    public async Task<ApiResponse<SolicitudResponseDto>?> ResolverSolicitudAsync(
        Guid id, ResolverSolicitudDto dto)
    {
        await AgregarTokenAsync();
        var response = await http.PutAsJsonAsync($"/api/solicitudes/{id}/resolver", dto);
        return await response.Content.ReadFromJsonAsync<ApiResponse<SolicitudResponseDto>>(_json);
    }

    public async Task<ApiResponse<object>?> RegistrarPagoFallidoAsync(PagoFallidoDto dto)
    {
        await AgregarTokenAsync();
        var response = await http.PostAsJsonAsync("/api/creditos/pagos/fallido", dto);
        return await response.Content.ReadFromJsonAsync<ApiResponse<object>>(_json);
    }

    public async Task<ApiResponse<CreditoResponseDto>?> RenovarCreditoAsync(Guid id)
    {
        await AgregarTokenAsync();
        var response = await http.PostAsJsonAsync($"/api/creditos/{id}/renovar", new { });
        return await response.Content.ReadFromJsonAsync<ApiResponse<CreditoResponseDto>>(_json);
    }
}