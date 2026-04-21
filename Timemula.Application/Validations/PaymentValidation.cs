using FluentValidation;
using Timemula.Application.Dtos;

namespace Timemula.Application.Validations;

public class PaymentValidation : AbstractValidator<PaymentModel>
{
    public PaymentValidation()
    {
        RuleFor(x => x.PaymentAmount)
            .NotEmpty()
            .WithMessage("Lütfen tutarı giriniz")
            .GreaterThan(0)
            .WithMessage("Tutar 0'dan büyük olmalıdır");

        RuleFor(x => x.CashBoxId)
             .GreaterThan(0)
             .WithMessage("Lüten kasayı seçiniz");

        RuleFor(x => x.Description)
            .NotEmpty()
            .WithMessage("Lütfen bir açıklama yazınız")
            .Length(10, 500)
            .WithMessage("Açıklama 10 karakterden küçük 500 karakterden büyük olamaz");

        RuleFor(x => x.SupplierId)
             .GreaterThan(0)
             .WithMessage("Lüten tedarikçi seçiniz");
    }
}
