using Application.Common;
using Application.Features.Abstractions.Authentication;
using Application.Features.Abstractions.Persistence;
using Application.Features.Authentication.Login.DTOs;
using Application.Features.Users.GetUser.DTOs;
using MediatR;

namespace Application.Features.Authentication.Login.Commands;

public sealed class LoginCommandHandler(
    IUserRepository userRepository,
    ITokenService tokenGenerationService,
    IPasswordHashingService passwordHashingService) : IRequestHandler<LoginCommand, Result<LoginResponseDto>>
{
    public async Task<Result<LoginResponseDto>> Handle(LoginCommand request, CancellationToken cancellationToken)
    {
        var user = await userRepository.GetUserByFilterAsync(new GetUserQueryDto(Id: null, Email: request.LoginRequestDto.Email), cancellationToken: cancellationToken);
        if (user is null || string.IsNullOrEmpty(request.LoginRequestDto.Password) || !passwordHashingService.VerifyPassword(user.PasswordHash, request.LoginRequestDto.Password))
        {
            return new Error("Auth.InvalidCredentials", "E-posta veya şifre yanlış.", ErrorType.Unauthorized);
        }

        var (accessToken, refreshToken) = await tokenGenerationService.GenerateTokensAsync(user.Id, user.Role, request.RefreshToken, cancellationToken);
        return new LoginResponseDto(user.Email, accessToken.Token, accessToken.Expiration, refreshToken.Token, refreshToken.Expiration);
    }
}