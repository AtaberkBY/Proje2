using Application.Common;
using Application.Features.Authentication.Logout.DTOs;
using MediatR;

namespace Application.Features.Authentication.Logout.Commands;

public sealed record LogoutCommand(LogoutRequestDto LogoutRequestDto) : IRequest<Result<LogoutResponseDto>>;