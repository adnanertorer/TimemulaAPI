using FluentValidation;
using Timemula.Domain.Enums;
namespace Timemula.Application.Dtos;

public class LessonPackageModel
{
    public long Id { get; set; }
    public int CategoryId { get; set; }
    public int SubCategoryId { get; set; }
    public long LessonId { get; set; }
    public long ParticipantTypeId { get; set; }
    public long CreatedBy { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public string ArtPackageName { get; set; }
    public int SeanceCount { get; set; }
    public decimal UnitPrice { get; set; }
    public decimal SeancePrice { get; set; }
    public decimal Discount { get; set; } = 0;
    public string Description { get; set; }
    public bool IsActive { get; set; } = true;
    public long? ParticipantId { get; set; }
    public int? MaxCapacity { get; set; }
    public int? Duration { get; set; }
}

public class LessonPackageModelValidation : AbstractValidator<LessonPackageModel>
{
    public LessonPackageModelValidation()
    {
        RuleFor(x => x.CategoryId)
            .GreaterThan(0)
            .WithMessage("Lütfen kategori seçiniz");

        RuleFor(x => x.SubCategoryId)
           .GreaterThan(0)
           .WithMessage("Lütfen alt kategori seçiniz");

        RuleFor(x => x.LessonId)
           .GreaterThan(0)
           .WithMessage("Lütfen ders seçiniz");

        RuleFor(x => x.ParticipantTypeId)
           .GreaterThan(0)
           .WithMessage("Lütfen katılımcı türünü seçiniz");

        RuleFor(x => x.ArtPackageName)
            .NotEmpty()
            .WithMessage("Lütfen paket adını belirtiniz");

        RuleFor(x => x.SeanceCount)
            .GreaterThan(0)
            .WithMessage("Seans adedini belirtiniz");

        RuleFor(x => x.UnitPrice)
            .GreaterThan(0)
            .WithMessage("Birim fiyatı belirtiniz");

        RuleFor(x => x.UnitPrice)
            .GreaterThan(0)
            .WithMessage("Seans fiyatını belirtiniz");

        When(i => i.ParticipantId == (int)ParticipantEnum.Grub, () =>
        {
            RuleFor(i => i.MaxCapacity).GreaterThan(0)
            .WithMessage("Lütfen maksimum öğrenci sayısını seçini");
        });

        RuleFor(x => x.Duration)
            .NotNull()
            .WithMessage("Seans süresi null olamaz")
           .GreaterThan(0)
           .WithMessage("Seans süresini belirtiniz");


        RuleFor(x => x.ParticipantId)
            .NotNull()
            .WithMessage("Seans katılım türü null olamaz")
           .GreaterThan(0)
           .WithMessage("Seans katılım türünü belirtiniz");
    }
}
