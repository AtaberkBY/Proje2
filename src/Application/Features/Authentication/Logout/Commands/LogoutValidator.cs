using FluentValidation;

namespace Application.Features.Authentication.Logout.Commands;

public class LogoutValidator : AbstractValidator<LogoutCommand>
{
    public LogoutValidator()
    {
        RuleFor(x => x.LogoutRequestDto.RefreshToken).NotEmpty().NotNull();
    }
}