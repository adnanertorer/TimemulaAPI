using FluentValidation;
using Timemula.Application.Dtos;
using Timemula.Domain.Enums;

namespace Timemula.Application.Validations;

public class CashBoxValidation : AbstractValidator<CashBoxModel>
{
    public CashBoxValidation()
    {
        RuleFor(x => x.CashBoxName).NotEmpty().WithMessage("Kasa adı boş olamaz");
        RuleFor(x => x.CashBoxName).MaximumLength(50).WithMessage("Kasa adı 50 karakterden fazla olamaz");
        RuleFor(x => x.CashBoxName).MinimumLength(3).WithMessage("Kasa adı 3 karakterden az olamaz");
        RuleFor(x => x.CashBoxType).NotEmpty().WithMessage("Kasa tipi boş olamaz");
        RuleFor(x => x.CashBoxType).GreaterThan(0).WithMessage("Kasa tipi seçiniz");
        When(x => x.CashBoxType == (int)CashBoxTypes.Bank, () =>
        {
            RuleFor(x => x.Iban).NotEmpty().WithMessage("IBAN boş olamaz");
            RuleFor(x => x.Iban).MaximumLength(26).WithMessage("IBAN 26 karakterden fazla olamaz");
            RuleFor(x => x.Iban).MinimumLength(26).WithMessage("IBAN 26 karakterden az olamaz");
            RuleFor(x => x.BankAccountNumber).NotEmpty().WithMessage("Banka hesap numarası boş olamaz");
        });
    }
}
