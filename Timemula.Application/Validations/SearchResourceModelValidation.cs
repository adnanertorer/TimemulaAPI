using FluentValidation;
using Timemula.Application.Dtos;

namespace Timemula.Application.Validations;

public class SearchResourceModelValidation : AbstractValidator<SearchResourceModel>
{
    public SearchResourceModelValidation()
    {
        RuleFor(i => i.SearchResourceName)
            .NotEmpty()
            .WithMessage("Search resource name is required.")
            .MaximumLength(50)
            .WithMessage("Search resource name must not exceed 50 characters.");
    }
}
