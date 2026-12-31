using Application.Common;
using Application.Features.Users.DTOs;
using MediatR;

namespace Application.Features.Users.GetAllUsers.Queries;

public sealed record GetAllUsersQuery : IRequest<Result<IReadOnlyList<UserResponseDto>>>;