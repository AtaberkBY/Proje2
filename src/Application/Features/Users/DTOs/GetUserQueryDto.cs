namespace Application.Features.Users.DTOs;

public sealed record GetUserQueryDto(Guid? Id = null, string? Email = null);