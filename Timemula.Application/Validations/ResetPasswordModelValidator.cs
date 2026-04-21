using FluentValidation;
using Timemula.Application.Dtos;

namespace Timemula.Application.Validations;

public sealed class ResetPasswordModelValidator : AbstractValidator<ResetPasswordModel>
{
    public ResetPasswordModelValidator()
    {
        RuleFor(x => x.Code)
            .NotEmpty()
            .WithMessage("Parola sifirlama kodu zorunludur.")
            .MaximumLength(128)
            .WithMessage("Parola sifirlama kodu gecersiz.");

        RuleFor(x => x.Password)
            .NotEmpty()
            .WithMessage("Yeni parola zorunludur.")
            .MinimumLength(8)
            .WithMessage("Yeni parola en az 8 karakter olmali.")
            .MaximumLength(128)
            .WithMessage("Yeni parola en fazla 128 karakter olabilir.")
            .Matches("[A-Z]")
            .WithMessage("Yeni parola en az bir buyuk harf icermelidir.")
            .Matches("[a-z]")
            .WithMessage("Yeni parola en az bir kucuk harf icermelidir.")
            .Matches("[0-9]")
            .WithMessage("Yeni parola en az bir rakam icermelidir.")
            .Matches("[^a-zA-Z0-9]")
            .WithMessage("Yeni parola en az bir ozel karakter icermelidir.");
    }
}
