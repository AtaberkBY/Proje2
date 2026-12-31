namespace Application.Features.Users.GetUser.DTOs;

public sealed record GetUserQueryDto(Guid? Id = null, string? Email = null);