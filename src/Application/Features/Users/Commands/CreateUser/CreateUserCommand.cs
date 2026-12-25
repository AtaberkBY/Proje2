using Application.Features.Abstractions.Authentication;
using Application.Features.Abstractions.Persistence;
using Application.Features.Users.DTOs;
using Domain.Entities;
using Domain.Exceptions;
using MediatR;

namespace Application.Features.Users.Commands.CreateUser;

public sealed record CreateUserCommand(string Name, string Email, string PasswordHash, string Role) : IRequest<UserDto>;

public sealed class CreateUserCommandHandler(
    IUserRepository userRepository,
    IPasswordHashingService passwordHashingService)
    : IRequestHandler<CreateUserCommand, UserDto>
{
    public async Task<UserDto> Handle(CreateUserCommand request, CancellationToken cancellationToken)
    {
        if (await userRepository.GetByEmailAsync(request.Email, cancellationToken) is not null)
            throw new ConflictException("Bu e-posta adresi zaten kayıtlı.");
        var user = new User(request.Name, request.Email, passwordHashingService.HashPassword(request.PasswordHash), request.Role);


        await userRepository.AddAsync(user, cancellationToken);

        return new UserDto(user.Id, user.Name, user.Email, user.PasswordHash, user.Role);
    }
}
