using Domain.Entities;
using Application.Features.Abstractions.Persistence;
using Microsoft.EntityFrameworkCore;
using Domain.Exceptions;
using Domain.Enums;
using Application.Features.Users.GetUser.DTOs;
using Application.Features.Users.UpdateUserRole.DTOs;

namespace Infrastructure.Persistence.Repositories;

public sealed class UserRepository(ApplicationDbContext context) : IUserRepository
{
    public async Task<User?> GetByEmailAsync(string email, CancellationToken cancellationToken = default)
        => await context.Users.FirstOrDefaultAsync(u => u.Email == email, cancellationToken);

    public async Task<User?> GetUserByFilterAsync(GetUserQueryDto dto, bool trackChanges = false, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(dto.Email) && dto.Id == Guid.Empty) return null;
        IQueryable<User> query = trackChanges ? context.Users : context.Users.AsNoTracking();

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

    // public async Task<User?> UpdateUserRoleAsync(UpdateUserRoleCommandDto dto, CancellationToken cancellationToken = default)
    // {
    //     if (!dto.UserId.HasValue && string.IsNullOrWhiteSpace(dto.Email)) return null;

    //     IQueryable<User> query = context.Users;
    //     query = dto.UserId.HasValue ? query.Where(u => u.Id == dto.UserId) :
    //     query.Where(u => u.Email == dto.Email);

    //     User? user = await query.SingleOrDefaultAsync(cancellationToken);
    //     if (user is null) return null;

    //     var role = Enum.Parse<RoleTypes>(dto.Role, ignoreCase: true);
    //     if (user.Role == role) return user;

    //     user.SetRole(role);
    //     user.SetUpdateDate();
    //     await context.SaveChangesAsync(cancellationToken);
    //     return user;
    // }

    public void Update(User user)
    {
        context.Users.Update(user);
        context.SaveChanges();
    }

    public void Delete(User user)
        => context.Users.Remove(user);
}
