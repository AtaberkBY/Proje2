using Application.Common;
using Application.Features.Abstractions.Authentication;
using Application.Features.Abstractions.Persistence;
using Application.Features.Authentication.Register.DTOs;
using Application.Features.Users.GetUser.DTOs;
using Domain.Entities;
using Domain.Enums;
using MediatR;

namespace Application.Features.Authentication.Register.Commands;

public sealed class RegisterCommandHandler(
    IUserRepository userRepository,
    IPasswordHashingService passwordHashingService,
    ITokenService tokenService)
    : IRequestHandler<RegisterCommand, Result<RegisterResponseDto>>
{
    public async Task<Result<RegisterResponseDto>> Handle(RegisterCommand request, CancellationToken cancellationToken)
    {
        if (await userRepository.GetUserByFilterAsync(new GetUserQueryDto(Id: null, Email: request.RegisterRequestDto.Email), cancellationToken: cancellationToken) is not null)
            return new Error("Auth.EmailAlreadyExists", "Bu e-posta adresi zaten kayıtlı.", ErrorType.Conflict);

        var user = new User(request.RegisterRequestDto.Name, request.RegisterRequestDto.Email, passwordHashingService.HashPassword(request.RegisterRequestDto.Password), RoleTypes.User);

        await userRepository.AddAsync(user, cancellationToken);
        var (accessToken, refreshToken) = await tokenService.GenerateTokensAsync(user.Id, user.Role, null, cancellationToken);

        return new RegisterResponseDto(user.Id, user.Name, user.Email, user.Role, accessToken, refreshToken);
    }
}
