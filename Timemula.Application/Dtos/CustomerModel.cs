using FluentValidation;
namespace Timemula.Application.Dtos;

public class CustomerModel
{
    public long Id { get; set; }
    public bool IsActive { get; set; } = true;
    public long CreatedBy { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public string? CitizenIdentityNumber { get; set; }
    public required string Name { get; set; }
    public required string Surname { get; set; } 
    public string? Phone { get; set; }
    public required string Gsm { get; set; }
    public required string Email { get; set; }
    public string? Address { get; set; } 
    public DateTime BirthDate { get; set; }
    public string? BirthPlace { get; set; }
    public string? Password { get; set; }
    public string? InstagramAddress { get; set; }
    public string? FacebookAddress { get; set; }
    public string? LinkedinAddress { get; set; }
    public int BloodGroupId { get; set; }
    public string? Disease { get; set; }
    public long? SearchResourceId { get; set; }
    public bool SmsRequest { get; set; } = false;
    public bool EmailRequest { get; set; } = true;
    public long? ParentTypeId { get; set; }
    public string? ParentIdentity { get; set; }
    public string? ParentName { get; set; }
    public string? ParentSurname { get; set; }
    public string? ParentEmail { get; set; }
    public string? ParentProf { get; set; }
    public string? InstagramParentAddress { get; set; }
    public string? FacebookParentAddress { get; set; }
    public string? LinkedinParentAddress { get; set; }
    public string? RefreshToken { get; set; }
    public DateTime? RefreshTokenEndDate { get; set; }
    public bool? IsAdult { get; set; }
    public int? Gender { get; set; }
}

public class CustomerModelValidation : AbstractValidator<CustomerModel>
{
    public CustomerModelValidation()
    {
        RuleFor(i => i.Address)
            .NotEmpty()
            .WithMessage("Adres alanı boş olamaz");

        RuleFor(i => i.Email)
            .NotEmpty()
            .WithMessage("E-Posta alanı boş olamaz")
            .EmailAddress()
            .WithMessage("Lütfen doğru formatta bir e-posta adresi yazınız");

        RuleFor(i => i.BirthDate)
            .NotNull().
            WithMessage("Doğum tarihi boş olamaz")
            .LessThan(DateTime.UtcNow)
            .WithMessage("Doğum tarihi şimdiden büyük olamaz");

        RuleFor(i => i.BloodGroupId)
            .GreaterThan(0)
            .WithMessage("Lütfen kan grubunu seçiniz");

        RuleFor(i => i.SmsRequest)
            .NotNull()
            .WithMessage("Sms mesaj izni boş olamaz");

        RuleFor(i => i.EmailRequest)
            .NotNull()
            .WithMessage("E-Posta mesaj izni boş olamaz");

        RuleFor(i => i.Name)
            .NotEmpty()
            .WithMessage("İsim alanı boş bırakılamaz");

        RuleFor(i => i.Surname)
            .NotEmpty()
            .WithMessage("Soyisim boş bırakılamaz");
    }
}


