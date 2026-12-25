namespace Application.Features.Authentication.Tokens.DTOs;

public record TokenDto(Guid UserId, string Token, DateTime Expiration);