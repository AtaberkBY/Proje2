using Application.Features.Authentication.Tokens.DTOs;

namespace Application.Features.Authentication.Register.DTOs;

public sealed record RegisterResponseDto(Guid Id, string Name, string Email, string Role, TokenDto AccessToken, TokenDto RefreshToken);