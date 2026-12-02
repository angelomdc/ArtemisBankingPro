using ABP.Application.DTOs.Users;
using ABP.Application.Features.Users.Commands;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace ABP.WebAPI.Controllers;

public partial class UsersController
{
    [HttpPut("{id}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Update(
        string id,
        [FromBody] UpdateUserRequest request,
        CancellationToken cancellationToken)
    {
        var adminId = User.FindFirst("sub")?.Value;

        if (string.IsNullOrEmpty(adminId))
            return Unauthorized();

        var model = new EditUserDto
        {
            Id = id,
            FirstName = request.FirstName,
            LastName = request.LastName,
            Identification = request.Identification,
            Email = request.Email,
            UserName = request.UserName,
            Password = request.Password,
            ConfirmPassword = request.ConfirmPassword,
            AdditionalBalance = request.AdditionalAmount
        };

        await _mediator.Send(
            new UpdateUserCommand(model, adminId),
            cancellationToken);

        return NoContent();
    }

    [HttpPatch("{id}/status")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> ChangeStatus(
        string id,
        [FromBody] ChangeUserStatusRequest request,
        CancellationToken cancellationToken)
    {
        var adminId = User.FindFirst("sub")?.Value;

        if (string.IsNullOrEmpty(adminId))
            return Unauthorized();

        await _mediator.Send(
            new ChangeUserStatusCommand(
                id,
                request.Status,
                adminId),
            cancellationToken);

        return NoContent();
    }
}
