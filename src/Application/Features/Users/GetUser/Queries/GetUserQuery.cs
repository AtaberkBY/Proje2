using Application.Common;
using Application.Features.Users.DTOs;
using Application.Features.Users.GetUser.DTOs;
using MediatR;

namespace Application.Features.Users.GetUser.Queries;

public sealed record GetUserQuery(GetUserQueryDto GetUserQueryDto) : IRequest<Result<UserResponseDto>>;
