using FluentValidation;

namespace Application.Features.Authentication.Login.Commands;

public class LoginCommandValidator : AbstractValidator<LoginCommand>
{
    public LoginCommandValidator()
    {
        RuleFor(x => x.LoginRequestDto.Email)
            .NotEmpty().WithMessage("Email adresi boş geçilemez.")
            .EmailAddress().WithMessage("Geçersiz email adresi formatı.");

        RuleFor(x => x.LoginRequestDto.Password)
            .NotEmpty().WithMessage("Şifre boş geçilemez.");
    }
}