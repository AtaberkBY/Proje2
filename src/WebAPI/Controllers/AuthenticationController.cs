using MediatR;
using Microsoft.AspNetCore.Mvc;
using Application.Features.Authentication.Tokens.Commands;
using Application.Features.Authentication.Tokens.DTOs;
using Application.Features.Authentication.Login.Commands;
using Application.Features.Authentication.Login.DTOs;

namespace WebAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public sealed class AuthenticationController(ISender sender) : ControllerBase
{
    [HttpPost("refresh-token")]
    [ProducesResponseType(typeof(TokenResponseDto), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status422UnprocessableEntity)]
    public async Task<ActionResult<TokenResponseDto>> RefreshTokens(
        CancellationToken cancellationToken)
    {
        if (!Request.Cookies.TryGetValue("refreshToken", out var refreshToken)
        || string.IsNullOrWhiteSpace(refreshToken))
        {
            return Problem(statusCode: StatusCodes.Status401Unauthorized);
        }

        var command = new RefreshTokensCommand(refreshToken);
        var (AccessTokenResult, RefreshTokenResult) = await sender.Send(command, cancellationToken);

        HttpContext.Response.Cookies.Append("refreshToken", RefreshTokenResult.Token,
        new CookieOptions
        {
            HttpOnly = true,
            Secure = true,
            SameSite = SameSiteMode.Strict,
            Expires = RefreshTokenResult.Expiration
        });

        return Ok(new TokenResponseDto(AccessTokenResult.Token, AccessTokenResult.Expiration));
    }

    [HttpPost("login")]
    [ProducesResponseType(typeof(TokenResponseDto), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status422UnprocessableEntity)]
    public async Task<ActionResult<TokenResponseDto>> Login(
        [FromBody] LoginRequestDto LoginRequestDto,
        CancellationToken cancellationToken)
    {
        HttpContext.Request.Cookies.TryGetValue("refreshToken", out var refreshToken);
        var command = new LoginCommand(LoginRequestDto, refreshToken);
        var result = await sender.Send(command, cancellationToken);

        HttpContext.Response.Cookies.Append("refreshToken", result.RefreshToken,
        new CookieOptions
        {
            HttpOnly = true,
            Secure = true,
            SameSite = SameSiteMode.Strict,
            Expires = result.RefreshTokenExpiration
        });

        return Ok(new TokenResponseDto(result.AccessToken, result.AccessTokenExpiration));
    }
}
