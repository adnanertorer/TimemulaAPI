using FluentValidation;
using Timemula.Application.Dtos;

namespace Timemula.Application.Validations;

public sealed class SupplierModelValidation : AbstractValidator<SupplierModel>
{
    public SupplierModelValidation()
    {
        RuleFor(i => i.CompanyName)
            .NotEmpty()
            .WithMessage("Lütfen şirket adını giriniz")
            .Length(2, 150)
            .WithMessage("Şirket adı 2 karakterden küçük 150 karakterden büyük olamaz");

        RuleFor(i => i.Authorized)
            .NotEmpty()
            .WithMessage("Lütfen yetkili adını giriniz")
            .Length(2, 50)
            .WithMessage("Yetkili adı 2 karakterden küçük 50 karakterden büyük olamaz");

        RuleFor(i => i.Phone)
            .NotEmpty()
            .WithMessage("Lütfen telefon numarasını giriniz")
            .Length(10, 20)
            .WithMessage("Telefon numarası 10 karakterden küçük 20 karakterden büyük olamaz");

         RuleFor(i => i.Address)
            .MaximumLength(500)
            .WithMessage("Adres 500 karakterden büyük olamaz");
    }
}
