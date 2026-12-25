namespace Application.Features.Authentication.Register.DTOs;

public sealed record RegisterRequestDto(string Name, string Email, string Password, string ConfirmPassword);