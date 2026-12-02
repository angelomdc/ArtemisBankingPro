using ABP.Application.DTOs.Users;
using ABP.Application.Features.Users.Commands;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace ABP.WebAPI.Controllers;

public partial class UsersController
{
    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Create(
        [FromBody] CreateUserRequest request,
        CancellationToken cancellationToken)
    {
        var role = request.Role?.Trim().ToLowerInvariant() switch
        {
            "administrador" => "Administrador",
            "cajero" => "Cajero",
            "cliente" => "Cliente",
            _ => null
        };

        if (role == null)
            return BadRequest(new
            {
                message = "El rol indicado no es valido."
            });

        return await CreateUserInternal(
            request, role, null, cancellationToken);
    }

    [HttpPost("commerce/{commerceId:int}")]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> CreateCommerceUser(
        int commerceId,
        [FromBody] CreateCommerceUserRequest request,
        CancellationToken cancellationToken)
    {
        if (!request.InitialAmount.HasValue)
            return BadRequest(new
            {
                message = "InitialAmount es requerido."
            });

        return await CreateUserInternal(
            request, "Comercio", commerceId,
            cancellationToken);
    }

    private async Task<IActionResult> CreateUserInternal(
        CreateCommerceUserRequest request,
        string role,
        int? commerceId,
        CancellationToken cancellationToken)
    {
        var adminId = User.FindFirst("sub")?.Value;

        if (string.IsNullOrEmpty(adminId))
            return Unauthorized();

        var model = new CreateUserDto
        {
            FirstName = request.FirstName,
            LastName = request.LastName,
            Identification = request.Identification,
            Email = request.Email,
            UserName = request.UserName,
            Password = request.Password,
            ConfirmPassword = request.ConfirmPassword,
            Role = role,
            CommerceId = commerceId,
            InitialBalance = request.InitialAmount ?? 0,
            SendTokenOnly = true
        };

        var result = await _mediator.Send(
            new CreateUserCommand(model, adminId),
            cancellationToken);

        if (result.Warning != null)
        {
            Response.Headers["X-Activation-Email-Status"] =
                "Failed";
        }

        var response = new Dictionary<string, object?>
        {
            ["id"] = result.UserId,
            ["userName"] = request.UserName.Trim(),
            ["email"] = request.Email.Trim(),
            ["role"] = role,
            ["isActive"] = false
        };

        if (commerceId.HasValue)
            response["commerceId"] = commerceId.Value;

        return CreatedAtAction(
            nameof(GetById),
            new { id = result.UserId },
            response);
    }
}
