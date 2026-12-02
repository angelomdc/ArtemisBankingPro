using System.Net;
using ABP.Application.Interfaces.Repositories;
using ABP.Application.Interfaces.Services;
using ABP.Domain.Enums;
using ABP.Infrastructure.Identity;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace ABP.Persistence.Services;

public class PasswordRecoveryService : IPasswordRecoveryService
{
    private readonly UserManager<ApplicationUser> _users;
    private readonly IAccountTokenService _tokens;
    private readonly IEmailService _email;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ILogger<PasswordRecoveryService> _logger;

    public PasswordRecoveryService(
        UserManager<ApplicationUser> users,
        IAccountTokenService tokens,
        IEmailService email,
        IUnitOfWork unitOfWork,
        ILogger<PasswordRecoveryService> logger)
    {
        _users = users;
        _tokens = tokens;
        _email = email;
        _unitOfWork = unitOfWork;
        _logger = logger;
    }

    public async Task<string?> RequestAsync(
        string username, string baseUrl)
    {
        var user = await _users.FindByNameAsync(username);

        if (user == null)
            return "No existe un usuario registrado con este nombre de usuario.";

        if (string.IsNullOrWhiteSpace(user.Email))
            return "Este usuario no tiene un correo electrónico registrado.";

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

                EnsureSuccess(
                    await _users.UpdateSecurityStampAsync(user));

                rawToken = await _tokens.GenerateAsync(
                    user.Id, TokenType.PasswordReset);
            });
        }
        catch (InvalidOperationException)
        {
            return "No fue posible generar la solicitud. Intente nuevamente.";
        }
        catch (DbUpdateException)
        {
            return "No fue posible generar la solicitud. Intente nuevamente.";
        }

        var link = baseUrl.TrimEnd('/') +
            "/Account/ResetPassword?token=" +
            Uri.EscapeDataString(rawToken);

        var body = $"""
            <h2>Restablecimiento de contraseña</h2>
            <p>Hola {WebUtility.HtmlEncode(user.FirstName)},</p>
            <p>Hemos recibido una solicitud para restablecer su contraseña.</p>
            <p><a href="{WebUtility.HtmlEncode(link)}">
                Restablecer contraseña
            </a></p>
            <p>Este enlace tiene una vigencia de 30 minutos.</p>
            <p>Artemis Banking Pro</p>
            """;

        try
        {
            await _email.SendAsync(
                user.Email,
                "Restablecimiento de contraseña",
                body);
        }
        catch (Exception)
        {
            _logger.LogError(
                "Password recovery email delivery failed.");

            return "No fue posible enviar el correo. Solicite un nuevo enlace.";
        }

        return null;
    }

    public async Task<string?> ValidateAsync(string token)
    {
        var record = await _tokens.FindAsync(
            token, TokenType.PasswordReset);

        if (record == null)
            return "El enlace de restablecimiento no es válido.";

        if (record.IsUsed)
            return "Este enlace de restablecimiento ya fue utilizado.";

        if (!_tokens.IsValid(record))
            return "El enlace de restablecimiento ha expirado. Solicite un nuevo restablecimiento de contraseña.";

        var user = await _users.FindByIdAsync(record.UserId);

        if (user == null)
            return "El enlace de restablecimiento no es válido.";

        return null;
    }

    public async Task<string?> ResetAsync(
        string token, string password)
    {
        var error = await ValidateAsync(token);

        if (error != null)
            return error;

        var record = await _tokens.FindAsync(
            token, TokenType.PasswordReset);

        if (record == null)
            return "El enlace no es válido.";

        var user = await _users.FindByIdAsync(record.UserId);

        if (user == null)
            return "El usuario no existe.";

        try
        {
            await _unitOfWork.ExecuteInTransactionAsync(async () =>
            {
                if (!_tokens.IsValid(record))
                    throw new InvalidOperationException(
                        "El token ya no es válido.");

                if (user.IsAdministrativelyDisabled ||
                    !user.IsPasswordRecoveryPending ||
                    !user.EmailConfirmed)
                {
                    throw new InvalidOperationException(
                        "La cuenta no permite restablecer la contrasena.");
                }

                var identityToken =
                    await _users.GeneratePasswordResetTokenAsync(user);

                EnsureSuccess(
                    await _users.ResetPasswordAsync(
                        user, identityToken, password));

                user.IsPasswordRecoveryPending = false;
                user.IsActive = true;
                user.EmailConfirmed = true;
                user.UpdatedAt = DateTime.UtcNow;

                EnsureSuccess(await _users.UpdateAsync(user));

                _tokens.MarkAsUsed(record);
            });
        }
        catch (InvalidOperationException ex)
        {
            return ex.Message;
        }
        catch (DbUpdateException)
        {
            return "No fue posible completar el cambio. Intente nuevamente.";
        }

        return null;
    }

    private static void EnsureSuccess(IdentityResult result)
    {
        if (!result.Succeeded)
        {
            throw new InvalidOperationException(
                string.Join(" ",
                    result.Errors.Select(x => x.Description)));
        }
    }
}


