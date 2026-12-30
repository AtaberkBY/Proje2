using Application.Common;
using Application.Features.Authentication.Login.DTOs;
using MediatR;

namespace Application.Features.Authentication.Login.Commands;

public sealed record LoginCommand(LoginRequestDto LoginRequestDto, string? RefreshToken = null) : IRequest<Result<LoginResponseDto>>;