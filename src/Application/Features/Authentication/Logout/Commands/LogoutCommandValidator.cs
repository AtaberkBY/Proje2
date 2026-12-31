using FluentValidation;

namespace Application.Features.Authentication.Logout.Commands;

public class LogoutCommandValidator : AbstractValidator<LogoutCommand>
{
    public LogoutCommandValidator()
    {
        RuleFor(x => x.LogoutRequestDto.RefreshToken).NotEmpty().NotNull();
    }
}