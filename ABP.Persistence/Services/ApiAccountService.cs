using System.Net;
using ABP.Application.Exceptions;
using ABP.Application.Interfaces.Repositories;
using ABP.Application.Interfaces.Services;
using ABP.Domain.Enums;
using ABP.Infrastructure.Identity;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace ABP.Persistence.Services;

public class ApiAccountService : IApiAccountService
{
    private readonly UserManager<ApplicationUser> _users;
    private readonly IAccountTokenService _tokens;
    private readonly IAccountActivationService _activation;
    private readonly IPasswordRecoveryService _recovery;
    private readonly IEmailService _email;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ILogger<ApiAccountService> _logger;

    public ApiAccountService(
        UserManager<ApplicationUser> users,
        IAccountTokenService tokens,
        IAccountActivationService activation,
        IPasswordRecoveryService recovery,
        IEmailService email,
        IUnitOfWork unitOfWork,
        ILogger<ApiAccountService> logger)
    {
        _users = users;
        _tokens = tokens;
        _activation = activation;
        _recovery = recovery;
        _email = email;
        _unitOfWork = unitOfWork;
        _logger = logger;
    }

    public async Task ConfirmAsync(string token)
    {
        var error = await _activation.ActivateAsync(token);

        if (error != null)
            throw new BadRequestException(error);
    }

    public async Task RequestResetTokenAsync(string userName)
    {
        var user = await _users.FindByNameAsync(
            userName.Trim());

        if (user == null)
            throw new BadRequestException(
                "El usuario indicado no existe.");

        var roles = await _users.GetRolesAsync(user);

        if (!roles.Contains("Administrador") &&
            !roles.Contains("Comercio"))
        {
            throw new BadRequestException(
                "Este usuario no puede utilizar la API.");
        }

        if (string.IsNullOrWhiteSpace(user.Email))
            throw new BadRequestException(
                "El usuario no tiene un correo registrado.");

        if (!user.EmailConfirmed)
            throw new BadRequestException(
                "Debe confirmar su cuenta primero.");

        string rawToken = string.Empty;

        try
        {
            await _unitOfWork.ExecuteInTransactionAsync(async () =>
            {
                if (user.IsAdministrativelyDisabled ||
                    !user.EmailConfirmed ||
                    (!user.IsActive && !user.IsPasswordRecoveryPending))
                {
                    throw new InvalidOperationException(
                        "La cuenta no permite recuperacion de contrasena.");
                }

                user.IsPasswordRecoveryPending = true;
                user.IsActive = false;
                user.UpdatedAt = DateTime.UtcNow;

                var result =
                    await _users.UpdateSecurityStampAsync(user);

                if (!result.Succeeded)
                    throw new InvalidOperationException(
                        "No fue posible actualizar el usuario.");

                rawToken = await _tokens.GenerateAsync(
                    user.Id,
                    TokenType.PasswordReset);
            });
        }
        catch (DbUpdateException)
        {
            throw new BadRequestException(
                "No fue posible generar el token.");
        }
        catch (InvalidOperationException)
        {
            throw new BadRequestException(
                "No fue posible generar el token.");
        }

        var body = $"""
            <h2>Token de restablecimiento de contrasena</h2>

            <p>Hola {WebUtility.HtmlEncode(user.FirstName)},</p>

            <p>Se ha generado un token para restablecer
            la contrasena de su cuenta.</p>

            <p><strong>User ID:</strong></p>
            <p>{WebUtility.HtmlEncode(user.Id)}</p>

            <p><strong>Token:</strong></p>
            <p>{WebUtility.HtmlEncode(rawToken)}</p>

            <p>Utilice estos datos en el endpoint
            /account/reset-password.</p>

            <p>El token tiene una vigencia de 30 minutos.</p>

            <p>Artemis Banking Pro</p>
            """;

        try
        {
            await _email.SendAsync(
                user.Email,
                "Token de restablecimiento de contrasena",
                body);
        }
        catch (Exception)
        {
            _logger.LogError(
                "API password recovery email failed.");

            throw new BadRequestException(
                "No fue posible enviar el correo. Solicite un nuevo token.");
        }
    }

    public async Task ResetPasswordAsync(
        string userId,
        string token,
        string password)
    {
        var record = await _tokens.FindAsync(
            token,
            TokenType.PasswordReset);

        if (record == null ||
            record.UserId != userId ||
            !_tokens.IsValid(record))
        {
            throw new BadRequestException(
                "El token es invalido, ha expirado o ya fue utilizado.");
        }

        var user = await _users.FindByIdAsync(userId);

        if (user == null)
            throw new BadRequestException(
                "El usuario indicado no existe.");

        var roles = await _users.GetRolesAsync(user);

        if (!roles.Contains("Administrador") &&
            !roles.Contains("Comercio"))
        {
            throw new BadRequestException(
                "Este usuario no puede utilizar la API.");
        }

        var error = await _recovery.ResetAsync(
            token, password);

        if (error != null)
            throw new BadRequestException(error);
    }
}

