using Application.Features.Authentication.Tokens.DTOs;
using Domain.Enums;

namespace Application.Features.Authentication.Register.DTOs;

public sealed record RegisterResponseDto(Guid Id, string Name, string Email, RoleTypes Role, TokenDto AccessToken, TokenDto RefreshToken);