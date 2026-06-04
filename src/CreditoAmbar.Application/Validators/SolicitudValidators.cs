using CreditoAmbar.Application.DTOs.Solicitudes;
using FluentValidation;

namespace CreditoAmbar.Application.Validators;

public class CrearSolicitudValidator : AbstractValidator<CrearSolicitudDto>
{
    public CrearSolicitudValidator()
    {
        RuleFor(x => x.ClienteId)
            .NotEmpty().WithMessage("El cliente es requerido.");

        RuleFor(x => x.GarantiaId)
            .NotEmpty().WithMessage("La garantía es requerida.");

        RuleFor(x => x.AvalId)
            .NotEmpty().WithMessage("El aval es requerido.");

        RuleFor(x => x.MontoSolicitado)
            .GreaterThan(0).WithMessage("El monto solicitado debe ser mayor a $0.")
            .LessThanOrEqualTo(500000).WithMessage("El monto máximo es $500,000.");

        RuleFor(x => x.PlazoSemanas)
            .InclusiveBetween(1, 52)
            .WithMessage("El plazo debe estar entre 1 y 52 semanas.");
    }
}

public class ResolverSolicitudValidator : AbstractValidator<ResolverSolicitudDto>
{
    private static readonly string[] DecisionesValidas =
        ["aprobar", "aprobar_monto_menor", "rechazar"];

    public ResolverSolicitudValidator()
    {
        RuleFor(x => x.Decision)
            .NotEmpty().WithMessage("La decisión es requerida.")
            .Must(d => DecisionesValidas.Contains(d.ToLower()))
            .WithMessage("La decisión debe ser: aprobar, aprobar_monto_menor o rechazar.");

        RuleFor(x => x.MontoAprobado)
            .NotNull().WithMessage("El monto aprobado es requerido.")
            .GreaterThan(0).WithMessage("El monto aprobado debe ser mayor a $0.")
            .When(x => x.Decision?.ToLower() == "aprobar_monto_menor");

        RuleFor(x => x.MotivoRechazo)
            .NotEmpty().WithMessage("El motivo de rechazo es requerido.")
            .When(x => x.Decision?.ToLower() == "rechazar");
    }
}