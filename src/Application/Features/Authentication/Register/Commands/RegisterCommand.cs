using Application.Features.Abstractions.Authentication;
using Application.Features.Abstractions.Persistence;
using Application.Features.Authentication.Register.DTOs;
using Domain.Entities;
using Domain.Enums;
using Domain.Exceptions;
using MediatR;

namespace Application.Features.Authentication.Register.Commands;

public sealed record RegisterCommand(RegisterRequestDto RegisterRequestDto) : IRequest<RegisterResponseDto>;

public sealed class RegisterCommandHandler(
    IUserRepository userRepository,
    IPasswordHashingService passwordHashingService,
    ITokenService tokenService)
    : IRequestHandler<RegisterCommand, RegisterResponseDto>
{
    public async Task<RegisterResponseDto> Handle(RegisterCommand request, CancellationToken cancellationToken)
    {
        if (await userRepository.GetByEmailAsync(request.RegisterRequestDto.Email, cancellationToken) is not null)
            throw new ConflictException("Bu e-posta adresi zaten kayıtlı.");

        var user = new User(request.RegisterRequestDto.Name, request.RegisterRequestDto.Email, passwordHashingService.HashPassword(request.RegisterRequestDto.Password), RoleTypes.User);

        await userRepository.AddAsync(user, cancellationToken);
        var (AccessToken, RefreshToken) = await tokenService.GenerateTokensAsync(user.Id, user.Role, null, cancellationToken);

        return new RegisterResponseDto(user.Id, user.Name, user.Email, user.Role, AccessToken, RefreshToken);
    }
}
