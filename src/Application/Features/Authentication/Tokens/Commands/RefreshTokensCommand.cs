namespace Application.Features.Authentication.Tokens.Commands;

using Application.Features.Abstractions.Authentication;
using Application.Features.Abstractions.Persistence;
using Application.Features.Authentication.Tokens.DTOs;
using MediatR;

public record RefreshTokensCommand(string RefreshToken) : IRequest<(TokenDto, TokenDto)>;

public class RefreshTokensCommandHandler(ITokenRepository tokenRepository, ITokenService tokenGenerationService, IUserRepository userRepository) : IRequestHandler<RefreshTokensCommand, (TokenDto, TokenDto)>
{
    public async Task<(TokenDto, TokenDto)> Handle(RefreshTokensCommand request, CancellationToken cancellationToken = default)
    {
        var token = await tokenRepository.GetByTokenValueAsync(request.RefreshToken, cancellationToken);
        if (token is null) throw new UnauthorizedAccessException("Refresh token süresi dolmuş veya geçersiz.");

        if (token.IsRevoked || token.ExpirationDate <= DateTime.UtcNow)
            throw new UnauthorizedAccessException("Refresh token süresi dolmuş veya geçersiz.");

        var user = await userRepository.GetByIdAsync(token.UserId, cancellationToken);
        if (user is null) throw new Exception("Kullanıcı bulunamadı");


        var (newAccessToken, newRefreshToken) = await tokenGenerationService.GenerateTokensAsync(token.UserId, user.Role, request.RefreshToken, cancellationToken);

        return (newAccessToken, newRefreshToken);
    }
}