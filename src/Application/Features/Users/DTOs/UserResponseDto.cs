using Domain.Enums;

namespace Application.Features.Users.DTOs;

public sealed record UserResponseDto(Guid Id, string Name, string Email, RoleTypes Role);