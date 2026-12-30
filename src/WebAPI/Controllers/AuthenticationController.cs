using MediatR;
using Microsoft.AspNetCore.Mvc;
using Application.Features.Authentication.Token.Commands;
using Application.Features.Authentication.Token.DTOs;
using Application.Features.Authentication.Login.Commands;
using Application.Features.Authentication.Login.DTOs;
using Application.Features.Authentication.Logout.DTOs;
using Application.Features.Authentication.Logout.Commands;
using Microsoft.AspNetCore.Authorization;
using Application.Features.Authentication.Register.DTOs;
using Application.Features.Authentication.Register.Commands;

namespace WebAPI.Controllers;

[Route("api/[controller]")]
[Produces("application/json")]
public sealed class AuthenticationController(ISender sender) : ApiControllerBase
{
    [HttpPost("refresh-token")]
    [Authorize]
    [ProducesResponseType(typeof(TokenResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<TokenResponseDto>> RefreshTokens(
        CancellationToken cancellationToken)
    {
        if (!Request.Cookies.TryGetValue("refreshToken", out var refreshToken)
            || string.IsNullOrWhiteSpace(refreshToken))
        {
            return Problem(statusCode: StatusCodes.Status401Unauthorized);
        }

        var result = await sender.Send(new RefreshTokensCommand(refreshToken), cancellationToken);
        if (result.IsFailure)
            return Problem(result.Error);

        var (accessTokenResult, refreshTokenResult) = result.Value;

        HttpContext.Response.Cookies.Append("refreshToken", refreshTokenResult.Token,
        new CookieOptions
        {
            HttpOnly = true,
            Secure = true,
            SameSite = SameSiteMode.Strict,
            Expires = refreshTokenResult.Expiration
        });

        return Ok(new TokenResponseDto(accessTokenResult.Token, accessTokenResult.Expiration));

    }

    [HttpPost("login")]
    [ProducesResponseType(typeof(TokenResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<TokenResponseDto>> Login(
        [FromBody] LoginRequestDto loginRequestDto,
        CancellationToken cancellationToken)
    {
        HttpContext.Request.Cookies.TryGetValue("refreshToken", out var refreshToken);
        var result = await sender.Send(new LoginCommand(loginRequestDto, refreshToken), cancellationToken);
        if (result.IsFailure)
            return Problem(result.Error);

        var loginResponse = result.Value;

        HttpContext.Response.Cookies.Append("refreshToken", loginResponse.RefreshToken,
        new CookieOptions
        {
            HttpOnly = true,
            Secure = true,
            SameSite = SameSiteMode.Strict,
            Expires = loginResponse.RefreshTokenExpiration
        });

        return Ok(new TokenResponseDto(loginResponse.AccessToken, loginResponse.AccessTokenExpiration));
    }

    [HttpPost("register")]
    [ProducesResponseType(typeof(RegisterResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public async Task<ActionResult<RegisterResponseDto>> Register(
        [FromBody] RegisterRequestDto registerRequestDto,
        CancellationToken cancellationToken)
    {
        var result = await sender.Send(new RegisterCommand(registerRequestDto), cancellationToken);
        if (result.IsFailure)
            return Problem(result.Error);

        var registerResponse = result.Value;
        HttpContext.Response.Cookies.Append("refreshToken", registerResponse.RefreshToken.Token, new CookieOptions
        {
            HttpOnly = true,
            Secure = true,
            SameSite = SameSiteMode.Strict,
            Expires = registerResponse.RefreshToken.Expiration
        });

        return Ok(new { registerResponse.Id, registerResponse.Name, registerResponse.Email, registerResponse.Role, registerResponse.AccessToken });
    }

    [HttpPost("logout")]
    [Authorize]
    [ProducesResponseType(typeof(LogoutResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<LogoutResponseDto>> Logout(
        CancellationToken cancellationToken)
    {
        if (!Request.Cookies.TryGetValue("refreshToken", out var refreshToken)
            || string.IsNullOrWhiteSpace(refreshToken))
        {
            return Problem(statusCode: StatusCodes.Status401Unauthorized);
        }

        var result = await sender.Send(new LogoutCommand(new LogoutRequestDto(refreshToken)), cancellationToken);
        return result.IsSuccess ? Ok(result.Value) : Problem(result.Error);
    }
}
