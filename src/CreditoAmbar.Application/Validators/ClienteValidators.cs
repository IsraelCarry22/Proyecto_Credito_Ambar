using CreditoAmbar.Application.DTOs.Clientes;
using FluentValidation;

namespace CreditoAmbar.Application.Validators;

public class CrearClienteValidator : AbstractValidator<CrearClienteDto>
{
    public CrearClienteValidator()
    {
        RuleFor(x => x.Nombre)
            .NotEmpty().WithMessage("El nombre es requerido.")
            .MaximumLength(80).WithMessage("El nombre no puede exceder 80 caracteres.");

        RuleFor(x => x.ApellidoPaterno)
            .NotEmpty().WithMessage("El apellido paterno es requerido.")
            .MaximumLength(60);

        RuleFor(x => x.TelefonoCelular)
            .NotEmpty().WithMessage("El teléfono celular es requerido.")
            .Matches(@"^\d{10}$").WithMessage("El teléfono debe tener 10 dígitos.");

        RuleFor(x => x.Curp)
            .Matches(@"^[A-Z]{4}\d{6}[HM][A-Z]{5}[A-Z0-9]\d$")
            .WithMessage("El CURP no tiene un formato válido.")
            .When(x => !string.IsNullOrEmpty(x.Curp));

        RuleFor(x => x.Rfc)
            .Matches(@"^[A-ZÑ&]{3,4}\d{6}[A-Z0-9]{3}$")
            .WithMessage("El RFC no tiene un formato válido.")
            .When(x => !string.IsNullOrEmpty(x.Rfc));

        RuleFor(x => x.Email)
            .EmailAddress().WithMessage("El email no tiene un formato válido.")
            .When(x => !string.IsNullOrEmpty(x.Email));
    }
}