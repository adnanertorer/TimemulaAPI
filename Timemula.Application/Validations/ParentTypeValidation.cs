using FluentValidation;
using Timemula.Application.Dtos;

namespace Timemula.Application.Validations;

public sealed class ParentTypeValidation : AbstractValidator<ParentTypeModel>
{
    public ParentTypeValidation()
    {
        RuleFor(i => i.ParentTypeName)
            .NotEmpty()
            .WithMessage("Parent type name cannot be empty.")
            .MaximumLength(150)
            .WithMessage("Parent type name cannot exceed 150 characters.");
    }
}
