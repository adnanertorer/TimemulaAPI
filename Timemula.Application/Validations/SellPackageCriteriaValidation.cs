using FluentValidation;
using Timemula.Domain.BusinessDtos;

namespace Timemula.Application.Validations;

public class SellPackageCriteriaValidation : AbstractValidator<SellPackageCriteria>
{
    public SellPackageCriteriaValidation()
    {
        RuleFor(x => x.DayAndHourList).NotNull().WithMessage("Lütfen gün ve saat seçiniz");
        RuleFor(x => x.LessonId).GreaterThan(0).WithMessage("Lütfen bir ders seçiniz");
        RuleFor(x => x.PackageId).GreaterThan(0).WithMessage("Lütfen bir paket seçiniz");
        RuleFor(x => x.StartTime).NotNull().WithMessage("Lütfen başlangıç tarihi seçiniz");
        RuleFor(x => x.EducatorId).GreaterThan(0).WithMessage("Lütfen bir eğitmen seçiniz");
        RuleFor(x => x.DayAndHourList).Must(x => x.Count > 0).WithMessage("Lütfen gün ve saat seçiniz");
        RuleFor(x => x.StartTime).Must(x => x.Date >= DateTime.UtcNow.Date).WithMessage("Başlangıç tarihi bugünden küçük olamaz");
        RuleFor(x => x.DayAndHourList).NotNull().When(x => x.StartTime.Date != DateTime.UtcNow.Date).WithMessage("Gün ve saat seçimi yapılmalıdır");
        RuleForEach(x => x.DayAndHourList).NotNull().WithMessage("Lütfen gün ve saat seçiniz");
        RuleForEach(x => x.DayAndHourList).Must(dayAndHour => dayAndHour.Day > 0 && dayAndHour.Day < 8).WithMessage("Gün seçimi hatalı");
        RuleForEach(x => x.DayAndHourList).Must(dayAndHour => !string.IsNullOrEmpty(dayAndHour.DayStartTime)).WithMessage("Başlama saati seçimi hatalı");
        RuleForEach(x => x.DayAndHourList).Must(dayAndHour => !string.IsNullOrEmpty(dayAndHour.DayFinishTime)).WithMessage("Bitiş saati seçimi hatalı");
    }
}
