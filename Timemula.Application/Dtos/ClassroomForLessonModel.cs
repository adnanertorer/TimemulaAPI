using FluentValidation;
namespace Timemula.Application.Dtos;

public class ClassroomForLessonModel
{
    public ClassroomModel Classroom { get; set; }
    public ClassroomLessonTemp Lesson {  get; set; }
    public long? CreatedBy { get; set; }
}

public class ClassroomLessonTemp
{
    public int MaxCapacity { get; set; }
    public int MinCapacity { get; set; }
    public long CategoryId { get; set; }
    public long SubCategoryId { get; set; }
    public long LessonId { get; set; }
    public long Id { get; set; }
}

public class ClassroomForLessonModelValidation : AbstractValidator<ClassroomForLessonModel>
{
    public ClassroomForLessonModelValidation()
    {
        RuleFor(x => x.Classroom.ClassromName).NotNull().WithMessage("Sınıf adı null olamaz").NotEmpty().WithMessage("Sınıf adı boş bırakılamaz");
        RuleFor(x => x.Classroom.Quta).GreaterThan(0).WithMessage("Sınıf kotası 0 dan büyük olmalıdır");

        RuleFor(x => x.Lesson.LessonId).GreaterThan(0).WithMessage("Lütfen ders seçiniz");
        RuleFor(x => x.Lesson.MaxCapacity).GreaterThan(0).WithMessage("Maksimum kapasite 0 dan büyük olmak zorundadır");
        RuleFor(x => x.Lesson.CategoryId).GreaterThan(0).WithMessage("Lütfen kategori seçiniz");
        RuleFor(x => x.Lesson.MinCapacity).GreaterThan(0).WithMessage("Minumum alt kapasite 0 dan büyük olmak zorundadır");
        RuleFor(x => x.Lesson.SubCategoryId).GreaterThan(0).WithMessage("Lütfen kategori seçiniz");
    }
}
