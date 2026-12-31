using Application.Common;
using Application.Features.Users.DTOs;
using Application.Features.Users.UpdateUserRole.DTOs;
using MediatR;

namespace Application.Features.Users.UpdateUserRole.Commands;

public sealed record UpdateUserRoleCommand(UpdateUserRoleCommandDto Dto)
    : IRequest<Result<UserResponseDto>>;

