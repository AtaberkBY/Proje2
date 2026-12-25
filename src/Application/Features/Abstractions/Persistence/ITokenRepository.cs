using Application.Features.Authentication.Tokens.DTOs;
using Domain.Entities;

namespace Application.Features.Abstractions.Persistence;

public interface ITokenRepository
{
    Task AddAsync(TokenDto tokenDto, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<RefreshToken>> GetByUserIdAsync(Guid userId, CancellationToken cancellationToken = default);

    Task<RefreshToken?> GetByTokenValueAsync(string token, CancellationToken cancellationToken = default);

    Task RevokeAllByUserIdAsync(Guid userId, CancellationToken cancellationToken = default);

    Task<bool> RevokeAsync(Guid userId, string token, CancellationToken cancellationToken = default);

    Task<bool> IsValidTokenAsync(Guid userId, string token, CancellationToken cancellationToken = default);
}