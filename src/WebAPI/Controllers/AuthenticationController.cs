using MediatR;
using Microsoft.AspNetCore.Mvc;
using Application.Features.Authentication.Tokens.Commands;
using Application.Features.Authentication.Tokens.DTOs;
using Application.Features.Authentication.Login.Commands;
using Application.Features.Authentication.Login.DTOs;
using Application.Features.Authentication.Logout.DTOs;
using Application.Features.Authentication.Logout.Commands;
using Microsoft.AspNetCore.Authorization;
using Application.Features.Authentication.Register.DTOs;
using Application.Features.Authentication.Register.Commands;

namespace WebAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public sealed class AuthenticationController(ISender sender) : ControllerBase
{
    [HttpPost("refresh-token")]
    [Authorize]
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

    [HttpPost("register")]
    [ProducesResponseType(typeof(RegisterRequestDto), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status422UnprocessableEntity)]
    public async Task<ActionResult<RegisterResponseDto>> Register(
        [FromBody] RegisterRequestDto registerRequestDto,
        CancellationToken cancellationToken)
    {
        var result = await sender.Send(new RegisterCommand(registerRequestDto), cancellationToken);
        if (result is null) return BadRequest();
        var RefreshToken = result.RefreshToken;
        HttpContext.Response.Cookies.Append("refreshToken", RefreshToken.Token, new CookieOptions
        {
            HttpOnly = true,
            Secure = true,
            SameSite = SameSiteMode.Strict,
            Expires = RefreshToken.Expiration
        });
        return Ok(new { result.Id, result.Name, result.Email, result.Role, result.AccessToken });
    }

    [HttpPost("logout")]
    [Authorize]
    [ProducesResponseType(typeof(LogoutResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<LogoutResponseDto>> Logout(
        CancellationToken cancellationToken)
    {
        HttpContext.Request.Cookies.TryGetValue("refreshToken", out var refreshToken);
        var result = await sender.Send(new LogoutCommand(new LogoutRequestDto(refreshToken!)), cancellationToken);
        return Ok(result);
    }
}
