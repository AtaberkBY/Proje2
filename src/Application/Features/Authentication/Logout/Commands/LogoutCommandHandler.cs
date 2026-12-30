using Application.Common;
using Application.Features.Abstractions.Persistence;
using Application.Features.Authentication.Logout.DTOs;
using MediatR;

namespace Application.Features.Authentication.Logout.Commands;

public sealed class LogoutCommandHandler(ITokenRepository tokenRepository) : IRequestHandler<LogoutCommand, Result<LogoutResponseDto>>
{
    public async Task<Result<LogoutResponseDto>> Handle(LogoutCommand request, CancellationToken cancellationToken)
    {
        var token = await tokenRepository.GetByTokenValueAsync(request.LogoutRequestDto.RefreshToken, cancellationToken);
        if (token is null)
            return new Error("Auth.TokenNotFound", "Token bulunamadı.", ErrorType.NotFound);

        if (!await tokenRepository.IsValidTokenAsync(token.UserId, request.LogoutRequestDto.RefreshToken, cancellationToken))
            return new Error("Auth.InvalidToken", "Geçersiz refresh token.", ErrorType.Unauthorized);

        await tokenRepository.RevokeAsync(token.UserId, request.LogoutRequestDto.RefreshToken, cancellationToken);
        return new LogoutResponseDto(true, "Çıkış başarılı.");
    }
}