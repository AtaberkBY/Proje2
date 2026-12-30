using Application.Common;
using Application.Features.Abstractions.Persistence;
using Application.Features.Users.DTOs;
using AutoMapper;
using MediatR;

namespace Application.Features.Users.Queries.GetAllUsers;

public sealed class GetAllUsersQueryHandler(IUserRepository userRepository, IMapper mapper) : IRequestHandler<GetAllUsersQuery, Result<IReadOnlyList<UserResponseDto>>>
{
    public async Task<Result<IReadOnlyList<UserResponseDto>>> Handle(GetAllUsersQuery request, CancellationToken cancellationToken)
    {
        var users = await userRepository.GetAllUsersAsync(cancellationToken);
        var response = mapper.Map<IReadOnlyList<UserResponseDto>>(users);
        return Result<IReadOnlyList<UserResponseDto>>.Success(response);
    }
}