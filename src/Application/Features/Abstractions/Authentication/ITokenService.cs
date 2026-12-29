using Application.Features.Authentication.Tokens.DTOs;
using Domain.Enums;

namespace Application.Features.Abstractions.Authentication;

public interface ITokenService
{
    Task<(TokenDto, TokenDto)> GenerateTokensAsync(Guid userId, RoleTypes role, string? existingRefreshToken, CancellationToken cancellationToken = default);
}