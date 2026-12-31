namespace Application.Features.Users.UpdateUserRole.DTOs;

public sealed record UpdateUserRoleCommandDto(
    string Role,
    Guid? UserId = null,
    string? Email = null
);
