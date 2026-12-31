using Application.Features.Users.GetUser.DTOs;
using Application.Features.Users.UpdateUserRole.DTOs;
using Domain.Entities;

namespace Application.Features.Abstractions.Persistence;

public interface IUserRepository
{
    Task<User?> GetUserByFilterAsync(GetUserQueryDto dto, bool trackChanges = default, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<User>> GetAllUsersAsync(CancellationToken cancellationToken = default);
    Task AddAsync(User user, CancellationToken cancellationToken = default);
    // Task<User?> UpdateUserRoleAsync(UpdateUserRoleCommandDto dto, CancellationToken cancellationToken = default);
    void Update(User user);
    void Delete(User user);
}
