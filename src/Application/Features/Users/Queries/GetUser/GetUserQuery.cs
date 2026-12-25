namespace Application.Features.Users.Queries.GetUser;

using Domain.Exceptions;
using Application.Features.Users.DTOs;
using MediatR;
using Application.Features.Abstractions.Persistence;

public sealed record GetUserQuery(Guid Id) : IRequest<UserResponseDto>;

public sealed class GetUserQueryHandler(IUserRepository userRepository) : IRequestHandler<GetUserQuery, UserResponseDto>
{
    public async Task<UserResponseDto> Handle(GetUserQuery request, CancellationToken cancellationToken)
    {
        var user = await userRepository.GetByIdAsync(request.Id, cancellationToken);
        if (user == null)
            throw new DomainException("Kullanıcı bulunamadı.");

        return new UserResponseDto(
            user.Id,
            user.Name,
            user.Email,
            user.Role
        );
    }
}