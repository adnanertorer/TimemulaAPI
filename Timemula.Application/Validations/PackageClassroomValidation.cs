using FluentValidation;
using Timemula.Application.Dtos;

namespace Timemula.Application.Validations;

public class PackageClassroomValidation: AbstractValidator<PackageClassroomModel>
{
    public PackageClassroomValidation()
    {
        RuleFor(x => x.LessonId).GreaterThan(0).WithMessage("Ders seçimi yapınız");
        RuleFor(x => x.ClassroomId).GreaterThan(0).WithMessage("Sınıf seçimi yapınız");
        RuleFor(x => x.MinCapacity).GreaterThan(0).WithMessage("Minimum kapasite 0'dan büyük olmalıdır");
        RuleFor(x => x.MaxCapacity).GreaterThan(0).WithMessage("Maksimum kapasite 0'dan büyük olmalıdır");
        RuleFor(x => x.Priority).GreaterThan(0).WithMessage("Öncelik 0'dan büyük olmalıdır");
    }
}
