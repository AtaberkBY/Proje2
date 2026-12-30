namespace Application.Features.Authentication.Token.Commands;

using Application.Common;
using Application.Features.Authentication.Token.DTOs;
using MediatR;

public sealed record RefreshTokensCommand(string RefreshToken) : IRequest<Result<(TokenDto, TokenDto)>>;