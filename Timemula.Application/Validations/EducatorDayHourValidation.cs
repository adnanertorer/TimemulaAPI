using FluentValidation;
using Timemula.Application.Dtos;

namespace Timemula.Application.Validations;

public class EducatorDayHourValidation : AbstractValidator<EducatorDaysHourModel>
{
    public EducatorDayHourValidation()
    {
        RuleFor(x => x.EducatorId)
            .GreaterThan(0)
            .WithMessage("Lütfen personel seçiniz");
        RuleFor(x => x.StartTime)
            .NotEmpty()
            .WithMessage("Mesai başlama saati eksik");
        RuleFor(x => x.FinishTime)
            .NotEmpty()
            .WithMessage("Mesai bitiş saati eksik");
        RuleFor(x => x.FinishTime)
            .GreaterThan(x => x.StartTime)
            .WithMessage("Mesai bitiş saati, mesai başlama saatinden büyük olmalıdır");
        RuleFor(x => x.Day)
            .GreaterThan(0)
            .WithMessage("Lütfen mesai günü seçiniz");
    }
}
