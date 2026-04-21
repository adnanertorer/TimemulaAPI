using FluentValidation;
using Timemula.Application.Dtos;

namespace Timemula.Application.Validations;

public class ArtPackageResourceValidation : AbstractValidator<ArtPackageResource>
{
    public ArtPackageResourceValidation()
    {
        RuleFor(x => x.ArtPackageName)
            .NotEmpty()
            .WithMessage("Paket adı boş olamaz");
        RuleFor(x => x.CategoryId).GreaterThan(0)
            .WithMessage("Kategori seçiniz");
        RuleFor(x => x.Duration).GreaterThan(0)
            .WithMessage("Süre 0'dan büyük olmalıdır");
        RuleFor(x => x.LessonId).GreaterThan(0)
            .WithMessage("Ders seçiniz");
        RuleFor(x => x.MaxCapacity).GreaterThan(0)
            .WithMessage("Maksimum kapasite 0'dan büyük olmalıdır");
        RuleFor(x => x.ParticipantId).GreaterThan(0)
            .WithMessage("Katılımcı seçiniz");
        RuleFor(x => x.ParticipantTypeId).GreaterThan(0)
            .WithMessage("Katılımcı tipi seçiniz");
        RuleFor(x => x.SeanceCount).GreaterThan(0)
            .WithMessage("Seans sayısı 0'dan büyük olmalıdır");
        RuleFor(x => x.SeancePrice).GreaterThan(0)
            .WithMessage("Seans fiyatı 0'dan büyük olmalıdır");
        RuleFor(x => x.SubCategoryId).GreaterThan(0)
            .WithMessage("Alt kategori seçiniz");
        RuleFor(x => x.UnitPrice).GreaterThan(0)
            .WithMessage("Birim fiyat 0'dan büyük olmalıdır");
    }
}
