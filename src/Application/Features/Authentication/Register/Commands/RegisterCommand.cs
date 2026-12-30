using Application.Common;
using Application.Features.Authentication.Register.DTOs;
using MediatR;

namespace Application.Features.Authentication.Register.Commands;

public sealed record RegisterCommand(RegisterRequestDto RegisterRequestDto) : IRequest<Result<RegisterResponseDto>>;
