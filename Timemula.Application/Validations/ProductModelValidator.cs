using FluentValidation;
using Timemula.Application.Dtos;

namespace Timemula.Application.Validations;

public sealed class ProductModelValidator : AbstractValidator<ProductModel>
{
    public ProductModelValidator()
    {
        RuleFor(x => x.Name)
            .NotNull()
            .WithMessage("Ürün adı null olamaz")
            .NotEmpty()
            .WithMessage("Ürün adı boş bırakılamaz")
            .MaximumLength(50)
            .WithMessage("Ürün adı en fazla 50 karakter olabilir");

        RuleFor(x => x.Price)
            .GreaterThan(0)
            .WithMessage("Ürün birim fiyatı 0 dan büyük olmalıdır");

        RuleFor(x => x.Description)
            .MaximumLength(250)
            .WithMessage("Açıklama 250 karakterden fazla olamaz");
    }
}