using FluentValidation;

namespace Application.Features.Authentication.Login.Commands;

public class LoginValidator : AbstractValidator<LoginCommand>
{
    public LoginValidator()
    {
        RuleFor(x => x.LoginRequestDto.Email)
            .NotEmpty()
            .EmailAddress();

        RuleFor(x => x.LoginRequestDto.Password)
            .NotEmpty();
    }
}