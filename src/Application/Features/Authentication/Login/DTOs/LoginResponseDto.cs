namespace Application.Features.Authentication.Login.DTOs;

public record LoginResponseDto(string Email, string AccessToken, DateTime AccessTokenExpiration, string RefreshToken, DateTime RefreshTokenExpiration);

