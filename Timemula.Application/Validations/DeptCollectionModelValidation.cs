using FluentValidation;
using Timemula.Application.Dtos;

namespace Timemula.Application.Validations;

public sealed class DeptCollectionModelValidation : AbstractValidator<DeptCollectionModel>
{
    public DeptCollectionModelValidation()
    {
        RuleFor(i => i.CollectionAmount).GreaterThan(0).WithMessage("Miktar 0 dan büyük olmalıdır.");
        RuleFor(i => i.CustomerId).GreaterThan(0).WithMessage("Müşteri bilgisi boş bırakılamaz.");
        RuleFor(i => i.CashBoxId).GreaterThan(0).WithMessage("Kasa bilgisi boş bırakılamaz.");
        RuleFor(i => i.Description)
            .NotNull().WithMessage("Lütfen açıklama giriniz.")
            .NotEmpty().WithMessage("Açıklama boş bırakılamaz.").When(i => !string.IsNullOrEmpty(i.Description))
            .MaximumLength(500).WithMessage("Açıklama 500 karakterden uzun olamaz.");
       
    }
}
