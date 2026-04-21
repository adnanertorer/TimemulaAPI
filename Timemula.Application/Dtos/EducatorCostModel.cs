using FluentValidation;
using Timemula.Domain.Enums;

namespace Timemula.Application.Dtos;

public class EducatorCostModel
{
    public long Id { get; set; }
    public long EducatorId { get; set; }
    public long PackageId { get; set; }
    public long LessonId { get; set; }
    public decimal Cost { get; set; }
    public string Description { get; set; }
    public DateTime CreatedAt { get; set; }
    public long CreatedBy { get; set; }
    public long TransactionType { get; set; }
    public DateTime? ChangedAt { get; set; }
    public int? ChangedBy { get; set; }
    public long? CashBoxId { get; set; }
    public DateTime? StartDate { get; set; }
    public DateTime? FinishDate { get; set; }
    public EducatorCostApproveEnum ApproveType { get; set; }
}

public class EducatorCostModelValidation : AbstractValidator<EducatorCostModel>
{
    public EducatorCostModelValidation()
    {
        When(i => i.ApproveType != EducatorCostApproveEnum.NoCost, () =>
        {
            RuleFor(i => i.CashBoxId)
                .GreaterThan(0)
                .WithMessage("Kasa bilgisi eksik, lütfen ödeme yapılan kasayı seçiniz");

            RuleFor(i => i.EducatorId)
                .GreaterThan(0)
                .WithMessage("Personel bilgisi eksik");

            RuleFor(i => i.PackageId)
                .GreaterThan(0)
                .WithMessage("Paket bilgisi eksik");

            RuleFor(i => i.LessonId)
                .GreaterThan(0)
                .WithMessage("Ders bilgisi eksik");

            RuleFor(i => i.Cost)
                .GreaterThan(0)
                .WithMessage("Ücret 0 dan büyük olmalıdır");

        }).Otherwise(() =>
        {
            RuleFor(i => i.EducatorId)
                .GreaterThan(0)
                .WithMessage("Personel bilgisi eksik");

            RuleFor(i => i.PackageId)
                .GreaterThan(0)
                .WithMessage("Paket bilgisi eksik");

            RuleFor(i => i.LessonId)
                .GreaterThan(0)
                .WithMessage("Ders bilgisi eksik");
        });
    }
}
