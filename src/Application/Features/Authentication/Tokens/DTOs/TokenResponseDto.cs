namespace Application.Features.Authentication.Tokens.DTOs;

public sealed record TokenResponseDto(string AccessToken, DateTime Expiration);