using Application.Features.Users.Queries.GetUser;
using Application.Features.Users.DTOs;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Application.Features.Users.Queries.GetAllUsers;
using Microsoft.AspNetCore.Authorization;
using Domain.Enums;


namespace WebAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public sealed class UserController(ISender sender) : ControllerBase
{
    [HttpGet("{Id:guid}")]
    [ProducesResponseType(typeof(UserResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<UserResponseDto>> Get(
        Guid Id,
        CancellationToken cancellationToken)
    {
        var result = await sender.Send(new GetUserQuery(Id), cancellationToken);
        return Ok(result);
    }


    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<UserResponseDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    //[Authorize(Policy = "GetAll")]
    [Authorize(Policy = "GetAll", Roles = nameof(RoleTypes.Admin))]
    public async Task<ActionResult<IReadOnlyList<UserResponseDto>>> GetAll(CancellationToken cancellationToken)
    {
        var result = await sender.Send(new GetAllUsersQuery(), cancellationToken);
        return Ok(result);
    }
}
