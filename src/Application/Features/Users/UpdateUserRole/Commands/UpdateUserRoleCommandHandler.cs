using Application.Common;
using Application.Features.Abstractions.Persistence;
using Application.Features.Users.DTOs;
using Application.Features.Users.GetUser.DTOs;
using AutoMapper;
using Domain.Entities;
using Domain.Enums;
using MediatR;

namespace Application.Features.Users.UpdateUserRole.Commands;

public sealed class UpdateUserRoleCommandHandler(
    IUserRepository userRepository,
    IApplicationDbContext context,
    IMapper mapper
)
    : IRequestHandler<UpdateUserRoleCommand, Result<UserResponseDto>>
{
    public async Task<Result<UserResponseDto>> Handle(
        UpdateUserRoleCommand request,
        CancellationToken cancellationToken)
    {
        var dto = request.Dto;

        User? user = await userRepository.GetUserByFilterAsync(new GetUserQueryDto(dto.UserId, dto.Email), cancellationToken: cancellationToken);
        if (user is null)
            return new Error("User.NotFound", "Kullanıcı bulunamadı.", ErrorType.NotFound);

        user.ChangeRole(Enum.Parse<RoleTypes>(dto.Role, ignoreCase: true));
        await context.SaveChangesAsync(cancellationToken);

        return Result<UserResponseDto>.Success(mapper.Map<UserResponseDto>(user));
    }
}