using FluentValidation;

namespace Timemula.Application.Dtos;

public class LoginResource
{
    public string Email { get; set; }
    public string Password { get; set; }
}

public class LoginResourceValidation: AbstractValidator<LoginResource>
{
    public LoginResourceValidation()
    {
        RuleFor(x => x.Email)
            .NotEmpty()
            .WithMessage("E-Posta adresi boş bırakılamaz")
            .EmailAddress()
            .WithMessage("Lütfen e-posta adresinizi kontrol ediniz");

        //RuleFor(x => x.Password)
        //    .NotEmpty()
        //    .WithMessage("Parola boş bırakılamaz")
        //    .Length(6, 10)
        //    .WithMessage("Parolanız en az 6 en fazla 10 karakter olabilir");
    }
}
