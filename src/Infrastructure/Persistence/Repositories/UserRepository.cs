using Domain.Entities;
using Application.Features.Abstractions.Persistence;
using Microsoft.EntityFrameworkCore;
using Domain.Exceptions;
using Domain.Enums;

namespace Infrastructure.Persistence.Repositories;

public sealed class UserRepository(ApplicationDbContext context) : IUserRepository
{
    public async Task<User?> GetByEmailAsync(string email, CancellationToken cancellationToken = default)
        => await context.Users.FirstOrDefaultAsync(u => u.Email == email, cancellationToken);

    public async Task<User?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
        => await context.Users.FirstOrDefaultAsync(u => u.Id == id, cancellationToken);

    public async Task<User?> GetByRoleAsync(RoleTypes role, CancellationToken cancellationToken = default)
        => await context.Users.FirstOrDefaultAsync(u => u.Role == role, cancellationToken);

    public async Task<IReadOnlyList<User>> GetAllAsync(CancellationToken cancellationToken = default)
        => await context.Users.AsNoTracking().ToListAsync(cancellationToken);

    public async Task AddAsync(User user, CancellationToken cancellationToken = default)
    {
        await context.Users.AddAsync(user, cancellationToken);
        await context.SaveChangesAsync(cancellationToken);
        // try
        // {
        //     await context.SaveChangesAsync(cancellationToken);
        // }
        // catch (DbUpdateException ex) when (ex.InnerException is Npgsql.PostgresException
        // {
        //     SqlState: Npgsql.PostgresErrorCodes.UniqueViolation,
        //     ConstraintName: "IX_Users_Email",
        // })
        // {
        //     throw new ConflictException("Bu e-posta adresi zaten kayıtlı.");
        // }
    }

    public void Update(User user)
    {
        context.Users.Update(user);
        context.SaveChanges();
    }

    public void Delete(User user)
        => context.Users.Remove(user);
}
