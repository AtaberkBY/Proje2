using Domain.Entities;
using Application.Features.Abstractions.Persistence;
using Microsoft.EntityFrameworkCore;
using Domain.Exceptions;
using Domain.Enums;
using Application.Features.Users.DTOs;

namespace Infrastructure.Persistence.Repositories;

public sealed class UserRepository(ApplicationDbContext context) : IUserRepository
{
    public async Task<User?> GetByEmailAsync(string email, CancellationToken cancellationToken = default)
        => await context.Users.FirstOrDefaultAsync(u => u.Email == email, cancellationToken);

    public async Task<User?> GetUserByFilterAsync(GetUserQueryDto dto, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(dto.Email) && dto.Id == Guid.Empty) return null;
        IQueryable<User> query = context.Users.AsNoTracking();

        query = dto.Id.HasValue ? query.Where(u => u.Id == dto.Id) : query;
        query = !string.IsNullOrWhiteSpace(dto.Email) ? query.Where(u => u.Email == dto.Email) : query;

        return await query.CountAsync(cancellationToken) > 1 ? null : await query.FirstOrDefaultAsync(cancellationToken);
    }


    public async Task<IReadOnlyList<User>> GetAllUsersAsync(CancellationToken cancellationToken = default)
        => await context.Users.AsNoTracking().OrderBy(u => u.CreatedDate).ToListAsync(cancellationToken);

    public async Task AddAsync(User user, CancellationToken cancellationToken = default)
    {
        await context.Users.AddAsync(user, cancellationToken);
        await context.SaveChangesAsync(cancellationToken);
    }

    public void Update(User user)
    {
        context.Users.Update(user);
        context.SaveChanges();
    }

    public void Delete(User user)
        => context.Users.Remove(user);
}
