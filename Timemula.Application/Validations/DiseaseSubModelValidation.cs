using FluentValidation;
using Timemula.Application.Dtos;

namespace Timemula.Application.Validations;

public sealed class DiseaseSubModelValidation : AbstractValidator<DiseaseSubModel>
{
    public DiseaseSubModelValidation()
    {
        RuleFor(i => i.IsRequiredDescription)
            .NotNull()
            .WithMessage("IsRequiredDescription cannot be null.");

        RuleFor(i => i.DiaseName)
            .NotNull()
            .WithMessage("DiaseName cannot be null.")
            .MaximumLength(150)
            .WithMessage("DiaseName cannot exceed 150 characters.");

        RuleFor(i => i.Description)
            .MaximumLength(500)
            .WithMessage("Description cannot exceed 500 characters.");

        RuleFor(i => i.DiaseMainId)
            .GreaterThan(0)
            .WithMessage("DiaseMainId must be greater than 0.");
    }
}
