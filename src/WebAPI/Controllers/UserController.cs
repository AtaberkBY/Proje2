using Application.Features.Users.Queries.GetUser;
using Application.Features.Users.DTOs;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Application.Features.Users.Queries.GetAllUsers;
using Microsoft.AspNetCore.Authorization;
using Domain.Enums;


namespace WebAPI.Controllers;

// ApiControllerBase'de var, burada tekrar etmeye gerek yok.
// [ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public sealed class UserController(ISender sender) : ApiControllerBase
{
    [HttpGet("getbyfilter")]
    [ProducesResponseType(typeof(UserResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<UserResponseDto>> Get(
        [FromQuery] string? Email,
        [FromQuery] Guid? Id,
        CancellationToken cancellationToken)
    {
        var queryDto = new GetUserQueryDto(Id, Email);
        var result = await sender.Send(new GetUserQuery(queryDto), cancellationToken);
        return result.IsSuccess ? Ok(result.Value) : Problem(result.Error);
    }


    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<UserResponseDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    //[Authorize(Policy = "GetAll")]
    [Authorize(Policy = "GetAll", Roles = nameof(RoleTypes.Admin))]
    public async Task<ActionResult<IReadOnlyList<UserResponseDto>>> GetAll(CancellationToken cancellationToken = default)
    {
        var result = await sender.Send(new GetAllUsersQuery(), cancellationToken);
        return result.IsSuccess ? Ok(result.Value) : Problem(result.Error);
    }
}
