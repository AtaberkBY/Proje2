using Application.Common;
using Application.Features.Users.DTOs;
using MediatR;

namespace Application.Features.Users.Queries.GetUser;

public sealed record GetUserQuery(GetUserQueryDto GetUserQueryDto) : IRequest<Result<UserResponseDto>>;
