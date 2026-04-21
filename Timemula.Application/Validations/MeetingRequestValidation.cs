using FluentValidation;
using Timemula.Application.Dtos;

namespace Timemula.Application.Validations;

public class MeetingRequestValidation : AbstractValidator<MeetingRequestModel>
{
    public MeetingRequestValidation()
    {
        RuleFor(x => x.RequestByName).NotEmpty().WithMessage("Randevu talep eden adı boş olamaz");
        RuleFor(x => x.RequestByName).MaximumLength(50).WithMessage("Randevu talep eden adı 50 karakterden fazla olamaz");
        RuleFor(x => x.RequestByName).MinimumLength(3).WithMessage("Randevu talep eden adı 3 karakterden az olamaz");
        RuleFor(x => x.MeetingDate).NotEmpty().WithMessage("Randevu tarihi boş olamaz");
        RuleFor(x => x.MeetingDate).GreaterThan(DateTime.UtcNow.Date).WithMessage("Randevu tarihi bugünden küçük olamaz");
        RuleFor(x => x.Title).NotEmpty().WithMessage("Randevu başlığı boş olamaz");
        RuleFor(x => x.Title).MaximumLength(50).WithMessage("Randevu başlığı 50 karakterden fazla olamaz");
        RuleFor(x => x.Title).MinimumLength(3).WithMessage("Randevu başlığı 3 karakterden az olamaz");
        RuleFor(x => x.RequestDescription).NotEmpty().WithMessage("Randevu açıklaması boş olamaz");
        RuleFor(x => x.RequestDescription).MaximumLength(500).WithMessage("Randevu açıklaması 500 karakterden fazla olamaz");
        RuleFor(x => x.RequestDescription).MinimumLength(3).WithMessage("Randevu açıklaması 3 karakterden az olamaz");
        RuleFor(x => x.RelationStaff).NotEmpty().WithMessage("İlgili personel boş olamaz");
        RuleFor(x => x.RelationStaff).GreaterThan(0).WithMessage("İlgili personel seçiniz");
    }
}
