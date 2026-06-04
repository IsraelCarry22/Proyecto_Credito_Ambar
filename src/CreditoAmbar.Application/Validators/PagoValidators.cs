using CreditoAmbar.Application.DTOs.Pagos;
using FluentValidation;

namespace CreditoAmbar.Application.Validators;

public class RegistrarPagoValidator : AbstractValidator<RegistrarPagoDto>
{
    public RegistrarPagoValidator()
    {
        RuleFor(x => x.PagoProgramadoId)
            .NotEmpty().WithMessage("El pago programado es requerido.");

        RuleFor(x => x.MontoPagado)
            .GreaterThan(0).WithMessage("El monto pagado debe ser mayor a $0.");

        RuleFor(x => x.MetodoPago)
            .NotEmpty().WithMessage("El método de pago es requerido.")
            .Must(m => new[] { "efectivo", "transferencia", "deposito" }.Contains(m.ToLower()))
            .WithMessage("El método de pago debe ser: efectivo, transferencia o deposito.");

        RuleFor(x => x.IdempotencyKey)
            .NotEmpty().WithMessage("La clave de idempotencia es requerida.")
            .MaximumLength(64);
    }
}