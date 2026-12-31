using Application.Features.Users.GetUser.Queries;
using Application.Features.Users.DTOs;
using Application.Features.Users.GetUser.DTOs;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Application.Features.Users.GetAllUsers.Queries;
using Microsoft.AspNetCore.Authorization;
using Domain.Enums;
using Application.Features.Users.UpdateUserRole.DTOs;
using Application.Features.Users.UpdateUserRole.Commands;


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
    // [Authorize(Policy = "GetAll", Roles = nameof(RoleTypes.Admin))]
    public async Task<ActionResult<IReadOnlyList<UserResponseDto>>> GetAll(CancellationToken cancellationToken = default)
    {
        var result = await sender.Send(new GetAllUsersQuery(), cancellationToken);
        return result.IsSuccess ? Ok(result.Value) : Problem(result.Error);
    }
    [Authorize(Roles = nameof(RoleTypes.Admin))]
    [HttpPatch("update-role")]
    [ProducesResponseType(typeof(UserResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<UserResponseDto>> UpdateRole(
    [FromBody] UpdateUserRoleCommandDto body,
        CancellationToken cancellationToken)
    {
        var command = new UpdateUserRoleCommand(body);
        var result = await sender.Send(command, cancellationToken);
        return result.IsSuccess ? Ok(result.Value) : Problem(result.Error);
    }

}
