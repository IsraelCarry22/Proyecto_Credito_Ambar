namespace CreditoAmbar.Application.DTOs.Empleados;

public record EmpleadoResponseDto(
    Guid Id,
    string Nombre,
    string ApellidoPaterno,
    string? ApellidoMaterno,
    string Email,
    string? Telefono,
    string Cargo,
    string? FotoUrl,
    bool Activo
);

public record CrearEmpleadoDto(
    string Nombre,
    string ApellidoPaterno,
    string? ApellidoMaterno,
    string Email,
    string Password,
    string? Telefono,
    string Cargo
);

public record ActualizarEmpleadoDto(
    string Nombre,
    string ApellidoPaterno,
    string? ApellidoMaterno,
    string? Telefono,
    string Cargo
);