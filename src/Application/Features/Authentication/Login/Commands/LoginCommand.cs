using Application.Features.Abstractions.Authentication;
using Application.Features.Abstractions.Persistence;
using Application.Features.Authentication.Login.DTOs;
using MediatR;

namespace Application.Features.Authentication.Login.Commands;

public sealed record LoginCommand(LoginRequestDto LoginRequestDto, string? RefreshToken = null) : IRequest<LoginResponseDto>;

public sealed class LoginCommandHandler(IUserRepository userRepository,
 ITokenService tokenGenerationService,
  IPasswordHashingService passwordHashingService) : IRequestHandler<LoginCommand, LoginResponseDto>
{
    public async Task<LoginResponseDto> Handle(LoginCommand request, CancellationToken cancellationToken)
    {
        var user = await userRepository.GetByEmailAsync(request.LoginRequestDto.Email, cancellationToken) ?? throw new Exception("E-posta veya şifre yanlış.");
        if (string.IsNullOrEmpty(request.LoginRequestDto.Password) || !passwordHashingService.VerifyPassword(user.PasswordHash, request.LoginRequestDto.Password))
        {
            throw new Exception("E-posta veya şifre yanlış.");
        }
        var (AccessToken, RefreshToken) = await tokenGenerationService.GenerateTokensAsync(user.Id, user.Role, request.RefreshToken, cancellationToken);
        return new LoginResponseDto(user.Email, AccessToken.Token, AccessToken.Expiration, RefreshToken.Token, RefreshToken.Expiration);
    }
}