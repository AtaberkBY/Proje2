using Application.Common;
using Application.Features.Users.DTOs;
using MediatR;

namespace Application.Features.Users.Queries.GetAllUsers;

public sealed record GetAllUsersQuery : IRequest<Result<IReadOnlyList<UserResponseDto>>>;