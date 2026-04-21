using FluentValidation;
using Timemula.Application.Dtos;

namespace Timemula.Application.Validations;

public class ClassroomValidation : AbstractValidator<ClassroomModel>
{
    public ClassroomValidation()
    {
        RuleFor(x => x.ClassromName)
            .NotEmpty()
            .WithMessage("Lütfen derslik adını yazınız");
        RuleFor(x => x.Quta)
            .GreaterThan(0)
            .WithMessage("Kota 0'dan büyük olmalıdır");
    }
}
