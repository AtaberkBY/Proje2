using Domain.Enums;

namespace Application.Features.Users.DTOs;

public sealed record UserDto(Guid Id, string Name, string Email, string PasswordHash, RoleTypes Role);