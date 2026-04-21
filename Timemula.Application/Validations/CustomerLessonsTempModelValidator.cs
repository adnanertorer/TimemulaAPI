using FluentValidation;
using Timemula.Application.Dtos;

namespace Timemula.Application.Validations;

public sealed class CustomerLessonsTempModelValidator : AbstractValidator<CustomerLessonsTempModel>
{
    public CustomerLessonsTempModelValidator()
    {
        RuleFor(x => x.ArtPackageId).GreaterThan(0).WithMessage("ArtPackageId must be greater than 0.");
        RuleFor(x => x.ClassroomId).GreaterThan(0).WithMessage("ClassroomId must be greater than 0.");
        RuleFor(x => x.EducatorId).GreaterThan(0).WithMessage("EducatorId must be greater than 0.");
        RuleFor(x => x.StartDate).LessThan(x => x.FinishDate).WithMessage("StartDate must be before FinishDate.");
        RuleFor(x => x.LessonId).GreaterThan(0).WithMessage("LessonId must be greater than 0.");
        RuleFor(x => x.UnicKey).MaximumLength(50).WithMessage("UnicKey must be at most 50 characters long.");
        RuleFor(x => x.IsDone).NotNull().WithMessage("IsDone must not be null.");
        RuleFor(x => x.StartDate).NotNull().WithMessage("Start date must not be null.");
        RuleFor(x => x.FinishDate).NotNull().WithMessage("Finish date must not be null.");
    }
}
