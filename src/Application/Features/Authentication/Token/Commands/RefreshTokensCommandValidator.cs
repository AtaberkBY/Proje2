using FluentValidation;

namespace Application.Features.Authentication.Token.Commands;

public sealed class RefreshTokensCommandValidator : AbstractValidator<RefreshTokensCommand>
{
    public RefreshTokensCommandValidator()
    {
        //TODO: Refresh token gereklidir 
    }
}