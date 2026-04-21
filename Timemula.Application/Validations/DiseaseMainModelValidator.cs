using FluentValidation;
using Timemula.Application.Dtos;

namespace Timemula.Application.Validations;

public sealed class DiseaseMainModelValidator : AbstractValidator<DiseaseMainModel>
{
    public DiseaseMainModelValidator()
    {
        RuleFor(i => i.DiseaseCategoryName)
            .NotEmpty()
            .WithMessage("Disease category name cannot be empty.")
            .MaximumLength(150)
            .WithMessage("Disease category name cannot exceed 150 characters.");
    }
}
