using Microsoft.AspNetCore.RateLimiting;
using ABP.Application.DTOs.Account;
using ABP.Application.Features.Account.Commands;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ABP.WebAPI.Controllers;

public partial class AccountController
{
    [HttpPost("confirm")]
    [EnableRateLimiting("Activation")]
    [AllowAnonymous]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Confirm(
        [FromBody] ConfirmAccountRequest request,
        CancellationToken cancellationToken)
    {
        await _mediator.Send(
            new ConfirmAccountCommand(request.Token),
            cancellationToken);

        return NoContent();
    }

    [HttpPost("get-reset-token")]
    [EnableRateLimiting("Recovery")]
    [AllowAnonymous]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> GetResetToken(
        [FromBody] GetResetTokenRequest request,
        CancellationToken cancellationToken)
    {
        await _mediator.Send(
            new GetResetTokenCommand(request.UserName),
            cancellationToken);

        return NoContent();
    }

    [HttpPost("reset-password")]
    [EnableRateLimiting("Recovery")]
    [AllowAnonymous]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> ResetPassword(
        [FromBody] ResetPasswordRequest request,
        CancellationToken cancellationToken)
    {
        await _mediator.Send(
            new ResetPasswordCommand(
                request.UserId,
                request.Token,
                request.Password,
                request.ConfirmPassword),
            cancellationToken);

        return NoContent();
    }
}

