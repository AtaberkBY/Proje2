using Application.Common;
using Application.Features.Abstractions.Authentication;
using Application.Features.Abstractions.Persistence;
using Application.Features.Authentication.Token.DTOs;
using Application.Features.Users.GetUser.DTOs;
using MediatR;

namespace Application.Features.Authentication.Token.Commands;

public sealed class RefreshTokensCommandHandler(
    ITokenRepository tokenRepository,
    ITokenService tokenGenerationService,
    IUserRepository userRepository) : IRequestHandler<RefreshTokensCommand, Result<(TokenDto, TokenDto)>>
{
    public async Task<Result<(TokenDto, TokenDto)>> Handle(RefreshTokensCommand request, CancellationToken cancellationToken = default)
    {
        var token = await tokenRepository.GetByTokenValueAsync(request.RefreshToken, cancellationToken);
        if (token is null || token.IsRevoked || token.ExpirationDate <= DateTime.UtcNow)
            return new Error("Auth.InvalidRefreshToken", "Refresh token süresi dolmuş veya geçersiz.", ErrorType.Unauthorized);

        var user = await userRepository.GetUserByFilterAsync(new GetUserQueryDto(Id: token.UserId, Email: null), cancellationToken: cancellationToken);
        if (user is null)
            return new Error("User.NotFound", "Kullanıcı bulunamadı.", ErrorType.NotFound);

        var (newAccessToken, newRefreshToken) = await tokenGenerationService.GenerateTokensAsync(token.UserId, user.Role, request.RefreshToken, cancellationToken);

        return Result<(TokenDto, TokenDto)>.Success((newAccessToken, newRefreshToken));
    }
}