using FluentValidation;
using Timemula.Application.Dtos;

namespace Timemula.Application.Validations;

public sealed class WarehouseModelValidator : AbstractValidator<WarehouseModel>
{
    public WarehouseModelValidator()
    {
        RuleFor(x => x.Amount)
            .GreaterThan(0)
            .WithMessage("Miktar 0 dan büyük olmalıdır");

        RuleFor(x => x.CurrentAccount)
            .GreaterThan(0)
            .WithMessage("Lütfen bir hesap seçiniz");

        RuleFor(x => x.PrType)
            .GreaterThan(0)
            .WithMessage("Lütfen bir işlem tipi seçiniz");

        RuleFor(x => x.ProductId)
            .GreaterThan(0)
            .WithMessage("Lütfen bir ürün seçiniz");

        RuleFor(x => x.UnitPrice)
            .GreaterThan(0)
            .WithMessage("Birim fiyat 0 dan büyük olmalıdır");
    }
}