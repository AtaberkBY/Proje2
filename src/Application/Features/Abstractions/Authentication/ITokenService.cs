using Application.Features.Authentication.Tokens.DTOs;

namespace Application.Features.Abstractions.Authentication;

public interface ITokenService
{
    Task<(TokenDto, TokenDto)> GenerateTokensAsync(Guid userId, string role, string? existingRefreshToken, CancellationToken cancellationToken = default);
}