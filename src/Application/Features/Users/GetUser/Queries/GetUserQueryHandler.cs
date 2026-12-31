namespace Application.Features.Users.GetUser.Queries;

using Application.Features.Users.DTOs;
using MediatR;
using Application.Features.Abstractions.Persistence;
using AutoMapper;
using Application.Common;

public sealed class GetUserQueryHandler(IUserRepository userRepository, IMapper mapper) : IRequestHandler<GetUserQuery, Result<UserResponseDto>>
{
    public async Task<Result<UserResponseDto>> Handle(GetUserQuery request, CancellationToken cancellationToken = default)
    {
        var user = await userRepository.GetUserByFilterAsync(request.GetUserQueryDto, cancellationToken: cancellationToken);
        if (user is null)
            return new Error("User.NotFound", "Kullanıcı bulunamadı.", ErrorType.NotFound);

        return mapper.Map<UserResponseDto>(user);
    }
}