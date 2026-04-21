using FluentValidation;
namespace Timemula.Application.Dtos;

public class StaffModel
{
    public long Id { get; set; }
    public bool IsActive { get; set; } = true;
    public long CreatedBy { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public string? IdentityNumber { get; set; }
    public required string Name { get; set; }
    public required string Surname { get; set; }
    public required string Gsm { get; set; }
    public string? Address { get; set; }
    public int StaffTypeId { get; set; }
    public int SalaryTypeId { get; set; }
    public decimal? SalaryAmount { get; set; }
    public int? CalendarOrder { get; set; }
    public required string Email { get; set; }
    public DateTime WorkStarDateTime { get; set; }
    public DateTime? WorkFinishDateTime { get; set; }
    public DateTime? BirthDate { get; set; }
    public bool IsTeacher { get; set; } = false;
}

public class StaffValidation : AbstractValidator<StaffModel>
{
    public StaffValidation()
    {
        RuleFor(x => x.Address)
        .NotEmpty()
        .WithMessage("Lütfen personelin adresiniz yazınız");

        RuleFor(x => x.Email)
        .NotEmpty()
        .WithMessage("Lütfen personelin mail adresini yazınız")
        .EmailAddress()
        .WithMessage("Lütfen email adresini doğru formatta yazınız");

        RuleFor(x => x.StaffTypeId)
        .GreaterThan(0)
        .WithMessage("Lütfen personel tipini seçiniz");

        RuleFor(x => x.Gsm).NotEmpty().WithMessage("Lütfen personelin telefon bilgisini yazınız");

        RuleFor(x => x.Name).NotEmpty().WithMessage("Lütfen personelin adını yazınız");

        RuleFor(x => x.Surname).NotEmpty().WithMessage("Lütfen personelin soyadını yazınız");

        RuleFor(x => x.IdentityNumber).NotEmpty().WithMessage("Lütfen personelin kimlik numarasını yazınız");

        RuleFor(x => x.BirthDate).NotEmpty().WithMessage("Lütfen personelin doğum tarihi yazınız");

        RuleFor(x => x.SalaryTypeId).GreaterThan(0).WithMessage("Lütfen personelin ücret tipini yazınız");

        RuleFor(x => x.WorkStarDateTime).NotEmpty().WithMessage("Lütfen personelin işe başlama tarihini yazınız")
        .LessThan(DateTime.UtcNow).WithMessage("İşe başlama tarihi bugünde sonra olamaz");
    }
}