using FluentValidation;
using Timemula.Application.Dtos;

namespace Timemula.Application.Validations;

public class SubCategoryValidation: AbstractValidator<SubCategoryModel>
{
    public SubCategoryValidation()
    {
        RuleFor(x => x.Name)
            .NotEmpty()
            .WithMessage("Lütfen alt kategori adını yazınız")
            .MaximumLength(50)
            .WithMessage("Alt kategori adı en fazla 50 karakter olabilir");

        RuleFor(x => x.CategoryId).GreaterThan(0)
            .WithMessage("Kategory Id 0 dan büyük olmalıdır");
    }
}
