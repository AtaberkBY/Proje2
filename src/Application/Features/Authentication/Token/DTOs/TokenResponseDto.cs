namespace Application.Features.Authentication.Token.DTOs;

public sealed record TokenResponseDto(string AccessToken, DateTime Expiration);