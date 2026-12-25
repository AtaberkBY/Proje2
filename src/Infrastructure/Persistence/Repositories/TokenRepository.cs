using Application.Features.Abstractions.Persistence;
using Application.Features.Authentication.Tokens.DTOs;
using Domain.Entities;
using Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence.Repositories
{
    sealed class TokenRepository(ApplicationDbContext context) : ITokenRepository
    {
        public async Task AddAsync(TokenDto tokenDto, CancellationToken cancellationToken = default)
        {
            var token = new RefreshToken(tokenDto.UserId, tokenDto.Token, tokenDto.Expiration, false, null);
            await context.RefreshTokens.AddAsync(token, cancellationToken);
            await context.SaveChangesAsync(cancellationToken);
        }

        public async Task<IReadOnlyList<RefreshToken>> GetByUserIdAsync(Guid userId, CancellationToken cancellationToken = default)
        {
            return await context.RefreshTokens.Where(x => x.UserId == userId)
            .OrderByDescending(x => x.CreatedDate)
            .AsNoTracking()
            .ToListAsync(cancellationToken);
        }

        public async Task<RefreshToken?> GetByTokenValueAsync(string token, CancellationToken cancellationToken = default)
        {
            return await context.RefreshTokens.FirstOrDefaultAsync(x => x.Token == token, cancellationToken);
        }

        public Task RevokeAllByUserIdAsync(Guid userId, CancellationToken cancellationToken = default)
        {
            throw new NotImplementedException();
        }

        public async Task<bool> IsValidTokenAsync(Guid userId, string token, CancellationToken cancellationToken = default)
        {
            return await context.RefreshTokens
                .AnyAsync(t => t.UserId == userId
                         && t.Token == token
                         && t.RevokedDate == null
                         && t.ExpirationDate > DateTime.UtcNow, cancellationToken: cancellationToken);
            // .ExecuteUpdateAsync(
            //     s => s.SetProperty(t => t.RevokedDate, DateTime.UtcNow).SetProperty(t => t.IsRevoked, true), cancellationToken);

            //return affected > 0;
        }

        public async Task<bool> RevokeAsync(Guid userId, string token, CancellationToken cancellationToken = default)
        {
            var result = await context.RefreshTokens
                .Where(t => t.UserId == userId
                         && t.Token == token
                         && t.RevokedDate == null
                         && t.ExpirationDate > DateTime.UtcNow)
                .ExecuteUpdateAsync(
                    s => s.SetProperty(t => t.RevokedDate, DateTime.UtcNow).SetProperty(t => t.IsRevoked, true), cancellationToken);

            return result > 0;
        }
    }
}