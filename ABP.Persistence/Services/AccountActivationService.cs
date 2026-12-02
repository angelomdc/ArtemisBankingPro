using System.Net;
using ABP.Application.Interfaces.Repositories;
using ABP.Application.Interfaces.Services;
using ABP.Domain.Enums;
using ABP.Infrastructure.Identity;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace ABP.Persistence.Services;

public class AccountActivationService : IAccountActivationService
{
    private readonly UserManager<ApplicationUser> _users;
    private readonly IAccountTokenService _tokens;
    private readonly IEmailService _email;
    private readonly IUnitOfWork _unitOfWork;

    public AccountActivationService(
        UserManager<ApplicationUser> users,
        IAccountTokenService tokens,
        IEmailService email,
        IUnitOfWork unitOfWork)
    {
        _users = users;
        _tokens = tokens;
        _email = email;
        _unitOfWork = unitOfWork;
    }

    public async Task<string> GenerateAsync(string userId)
    {
        var user = await _users.FindByIdAsync(userId)
            ?? throw new InvalidOperationException(
                "El usuario no existe.");

        if (user.IsActive || user.EmailConfirmed || user.IsAdministrativelyDisabled)
            throw new InvalidOperationException(
                "La cuenta ya fue activada.");

        return await _tokens.GenerateAsync(
            user.Id, TokenType.AccountActivation);
    }

    public async Task SendAsync(
        string userId,
        string token,
        string baseUrl, bool sendTokenOnly = false)
    {
        var user = await _users.FindByIdAsync(userId)
            ?? throw new InvalidOperationException(
                "El usuario no existe.");

        if (string.IsNullOrWhiteSpace(user.Email))
            throw new InvalidOperationException(
                "El usuario no tiene correo registrado.");

        if (sendTokenOnly)
        {
            var tokenBody = $"""
                <h2>Token de activacion de cuenta</h2>

                <p>Hola {WebUtility.HtmlEncode(user.FirstName)},</p>

                <p>Su cuenta ha sido creada correctamente
                en Artemis Banking Pro.</p>

                <p>Utilice el siguiente token en
                /account/confirm:</p>

                <p><strong>{WebUtility.HtmlEncode(token)}</strong></p>

                <p>Este token solamente puede utilizarse una vez.</p>

                <p>Artemis Banking Pro</p>
                """;

            await _email.SendAsync(
                user.Email,
                "Token de activacion de cuenta",
                tokenBody);

            return;
        }

        var link = baseUrl.TrimEnd('/') +
            "/Account/Activate?token=" +
            Uri.EscapeDataString(token);

        var body = $"""
            <h2>Bienvenido a Artemis Banking Pro</h2>
            <p>Hola {WebUtility.HtmlEncode(user.FirstName)},</p>
            <p>Su cuenta ha sido creada correctamente.</p>
            <p>Para activar su cuenta, utilice el siguiente enlace:</p>
            <p>
                <a href="{WebUtility.HtmlEncode(link)}">
                    Activar mi cuenta
                </a>
            </p>
            <p>Este enlace solamente puede utilizarse una vez.</p>
            <p>Artemis Banking Pro</p>
            """;

        await _email.SendAsync(
            user.Email,
            "Activación de cuenta - Artemis Banking Pro",
            body);
    }

    public async Task<string?> ActivateAsync(string token)
    {
        var record = await _tokens.FindAsync(
            token, TokenType.AccountActivation);

        if (record == null)
            return "El enlace de activación no es válido.";

        if (record.IsUsed)
            return "Este enlace de activación ya fue utilizado.";

        if (!_tokens.IsValid(record))
            return "El enlace de activación no es válido.";

        var user = await _users.FindByIdAsync(record.UserId);

        if (user == null)
            return "El enlace de activación no es válido.";

        if (user.IsActive || user.EmailConfirmed || user.IsAdministrativelyDisabled)
            return "Esta cuenta ya fue activada.";

        try
        {
            await _unitOfWork.ExecuteInTransactionAsync(async () =>
            {
                user.IsActive = true;
                user.EmailConfirmed = true;
                user.UpdatedAt = DateTime.UtcNow;

                var result =
                    await _users.UpdateSecurityStampAsync(user);

                if (!result.Succeeded)
                {
                    throw new InvalidOperationException(
                        "No fue posible activar la cuenta.");
                }

                _tokens.MarkAsUsed(record);
            });
        }
        catch (DbUpdateException)
        {
            return "No fue posible activar la cuenta. Intente nuevamente.";
        }
        catch (InvalidOperationException)
        {
            return "No fue posible activar la cuenta.";
        }

        return null;
    }
}


