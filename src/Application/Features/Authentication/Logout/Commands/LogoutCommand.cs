using Application.Features.Abstractions.Persistence;
using Application.Features.Authentication.Logout.DTOs;
using MediatR;

namespace Application.Features.Authentication.Logout.Commands;

public sealed record LogoutCommand(LogoutRequestDto LogoutRequestDto) : IRequest<LogoutResponseDto>;


public sealed class LogoutCommandHandler(ITokenRepository tokenRepository) : IRequestHandler<LogoutCommand, LogoutResponseDto>
{
    public async Task<LogoutResponseDto> Handle(LogoutCommand request, CancellationToken cancellationToken)
    {
        var token = await tokenRepository.GetByTokenValueAsync(request.LogoutRequestDto.RefreshToken, cancellationToken);
        if (token is null) throw new Exception("Token not found");
        if (!await tokenRepository.IsValidTokenAsync(token.UserId, request.LogoutRequestDto.RefreshToken, cancellationToken)) throw new Exception("Token is not valid");

        await tokenRepository.RevokeAsync(token.UserId, request.LogoutRequestDto.RefreshToken, cancellationToken);
        return new LogoutResponseDto(true, "Logout successful");
    }
}