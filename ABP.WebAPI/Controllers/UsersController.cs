using ABP.Application.Features.Users.Queries;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ABP.WebAPI.Controllers;

[ApiController]
[Route("api/users")]
[Authorize(Roles = "Administrador")]
[ProducesResponseType(StatusCodes.Status401Unauthorized)]
[ProducesResponseType(StatusCodes.Status403Forbidden)]
public partial class UsersController : ControllerBase
{
    private readonly IMediator _mediator;

    public UsersController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> GetAll(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        [FromQuery] string? role = null,
        CancellationToken cancellationToken = default)
    {
        var result = await _mediator.Send(
            new GetUsersQuery(page, pageSize, role),
            cancellationToken);

        return Ok(new
        {
            result.Page,
            result.PageSize,
            result.TotalRecords,
            result.TotalPages,

            Data = result.Data.Select(x => new
            {
                x.Id,
                x.UserName,
                x.Identification,
                x.FirstName,
                x.LastName,
                x.Email,
                x.Role,
                x.IsActive
            })
        });
    }

    [HttpGet("commerce")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> GetCommerceUsers(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        CancellationToken cancellationToken = default)
    {
        var result = await _mediator.Send(
            new GetCommerceUsersQuery(page, pageSize),
            cancellationToken);

        return Ok(new
        {
            result.Page,
            result.PageSize,
            result.TotalRecords,
            result.TotalPages,

            Data = result.Data.Select(x => new
            {
                x.Id,
                x.UserName,
                x.Identification,
                x.FirstName,
                x.LastName,
                x.Email,
                x.Role,
                x.CommerceId,
                x.CommerceName,
                x.IsActive
            })
        });
    }

    [HttpGet("{id}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(
        string id,
        CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(
            new GetUserDetailQuery(id),
            cancellationToken);

        return Ok(result);
    }
}
