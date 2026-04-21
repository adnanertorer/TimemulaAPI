using FluentValidation;

namespace Timemula.Application.Dtos;

public class RegisterCompanyModel
{
    public required string CompanyName { get; set; }
    public required string CompanyPhone { get; set; }
    public required string CompanyAddress { get; set; }
    public required string Email { get; set; }
    public required string Password { get; set; }
    public required string Name { get; set; }
    public required string Surname { get; set; }
    public int CityId { get; set; }
    public int DistrictId { get; set; }
}

public class RegisterCompanyModelValidator : AbstractValidator<RegisterCompanyModel>
{
    public RegisterCompanyModelValidator()
    {
        RuleFor(x => x.Email)
            .NotEmpty()
            .WithErrorCode("01").WithMessage("E-Posta alanı boş olamaz")
            .EmailAddress()
            .WithErrorCode("02").WithMessage("Lütfen mail adresinizi kontrol ediniz");


        RuleFor(x => x.CompanyName).NotEmpty()
            .WithErrorCode("03").WithMessage("Firma adı boş olamaz");

        RuleFor(x => x.CompanyPhone).NotEmpty()
            .WithErrorCode("04").WithMessage("Telefon boş olamaz");

        RuleFor(x => x.Password).NotEmpty()
            .WithErrorCode("05").WithMessage("Parola boş olamaz");

        RuleFor(x => x.Name).NotEmpty().WithMessage("Lütfen adınızı yazınız");

        RuleFor(x => x.Name).NotEmpty().WithMessage("Lütfen soyadınızı yazınız");

        RuleFor(x => x.CompanyAddress).NotEmpty().WithMessage("Lütfen firma adresini yazınız");
        RuleFor(x => x.CityId).GreaterThan(0).WithMessage("Lütfen bir şehir seçiniz");
        RuleFor(x => x.DistrictId).GreaterThan(0).WithMessage("Lütfen bir ilçe seçiniz");
    }
}
