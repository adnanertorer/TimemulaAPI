using FluentValidation;
using Timemula.Domain.Entities;

namespace Timemula.Application.Validations;

public class LessonValidation : AbstractValidator<Lesson>
{
    public LessonValidation()
    {
        RuleFor(x => x.LessonName)
            .NotEmpty()
            .WithMessage("Lütfen ders adını yazınız");

        RuleFor(x => x.LessonName)
            .MaximumLength(50)
            .WithMessage("Ders adı en fazla 50 karakter olabilir");

        RuleFor(x => x.CategoryId)
            .GreaterThan(0)
            .WithMessage("Lütfen bir kategori seçiniz");

        RuleFor(x => x.SubCategoryId)
            .GreaterThan(0)
            .WithMessage("Lütfen bir alt kategori seçiniz");
    }
}
