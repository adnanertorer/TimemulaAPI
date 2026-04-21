using FluentValidation;
using Timemula.Domain.Entities;
using Timemula.WebApi.Domain.Resources;

namespace Timemula.Application.Validations;

public class CategoryValidation: AbstractValidator<Category>
{
    public CategoryValidation()
    {
        RuleFor(x => x.CategoryName)
        .NotEmpty()
        .WithMessage("Lütfen kategori adını yazınız");

        RuleFor(x => x.CategoryName)
            .MaximumLength(50)
            .WithMessage("Kategori adı en fazla 50 karakter olabilir");
    }
}

public class CategoryModelValidation: AbstractValidator<CategoryModel>
{
    public CategoryModelValidation()
    {
        RuleFor(x => x.CategoryName)
        .NotEmpty()
        .WithMessage("Lütfen kategori adını yazınız");

        RuleFor(x => x.CategoryName)
            .MaximumLength(50)
            .WithMessage("Kategori adı en fazla 50 karakter olabilir");
    }
}
