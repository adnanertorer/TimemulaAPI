using FluentValidation;
using Timemula.Application.Dtos;

namespace Timemula.Application.Validations;

public class LessonEducatorValidation : AbstractValidator<LessonEducatorModel>
{
    public LessonEducatorValidation()
    {
        RuleFor(x => x.StaffId).GreaterThan(0).WithMessage("Lütfen bir personel seçiniz");
        //RuleFor(x => x.SeansPrice).GreaterThan(0).WithMessage("Lütfen bir fiyat giriniz");
        RuleFor(x => x.LessonId).GreaterThan(0).WithMessage("Lütfen bir ders seçiniz");
    }
}
