namespace Application.Features.Authentication.Token.DTOs;

public record TokenDto(Guid UserId, string Token, DateTime Expiration);