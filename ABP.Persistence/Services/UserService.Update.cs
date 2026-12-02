using ABP.Application.DTOs.Users;
using ABP.Domain.Entities;
using ABP.Domain.Enums;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace ABP.Persistence.Services;

public partial class UserService
{
    public async Task<string?> UpdateAsync(
        EditUserDto model,
        string performedByUserId, bool allowCommerce = false)
    {
        if (model.Id == performedByUserId)
            return "No puede editar su propia cuenta desde este modulo.";

        var user = await _userManager.FindByIdAsync(model.Id);

        if (user == null)
            return "El usuario seleccionado no existe.";

        var roles = await _userManager.GetRolesAsync(user);

        if (roles.Contains("Comercio") && !allowCommerce)
            return "Este usuario no puede administrarse desde este modulo.";

        if (string.IsNullOrWhiteSpace(model.FirstName) ||
            string.IsNullOrWhiteSpace(model.LastName) ||
            string.IsNullOrWhiteSpace(model.Identification) ||
            string.IsNullOrWhiteSpace(model.Email) ||
            string.IsNullOrWhiteSpace(model.UserName))
        {
            return "Complete todos los campos requeridos.";
        }

        if (model.FirstName.Length > 100 ||
            model.LastName.Length > 100 ||
            model.Identification.Length > 20 ||
            model.Email.Length > 256 ||
            model.UserName.Length > 100)
        {
            return "Uno de los campos excede la longitud permitida.";
        }

        if (!new EmailAddressAttribute().IsValid(model.Email))
            return "El correo electronico no es valido.";

        if (!string.IsNullOrEmpty(model.Password) && model.Password != model.ConfirmPassword)
            return "Las contrasenas deben coincidir.";

        if (model.AdditionalBalance < 0)
            return "El monto adicional no puede ser negativo.";

        if (model.AdditionalBalance > 9999999999999999.99m ||
            decimal.Round(model.AdditionalBalance, 2)
                != model.AdditionalBalance)
        {
            return "El monto adicional no es valido.";
        }

        if (!roles.Contains("Cliente") && !roles.Contains("Comercio") &&
            model.AdditionalBalance != 0)
        {
            return "El monto adicional solo aplica para clientes y comercios.";
        }

        var identification = model.Identification.Trim()
            .Replace("-", "").Replace(" ", "");

        if (string.IsNullOrWhiteSpace(identification))
            return "La cedula es requerida.";

        if (await _context.Users.AnyAsync(x =>
            x.Identification == identification &&
            x.Id != model.Id))
        {
            return "Ya existe otro usuario con esta cedula.";
        }

        var emailOwner = await _userManager.FindByEmailAsync(
            model.Email.Trim());

        if (emailOwner != null && emailOwner.Id != model.Id)
            return "Ya existe otro usuario con este correo.";

        var usernameOwner = await _userManager.FindByNameAsync(
            model.UserName.Trim());

        if (usernameOwner != null &&
            usernameOwner.Id != model.Id)
        {
            return "Ya existe otro usuario con este nombre de usuario.";
        }

        // Until email-change verification is implemented,
        // do not redirect pending activation links.
        if (!user.EmailConfirmed &&
            !string.Equals(user.Email, model.Email.Trim(),
                StringComparison.OrdinalIgnoreCase))
        {
            return "Active la cuenta antes de modificar su correo.";
        }

        try
        {
            await _unitOfWork.ExecuteInTransactionAsync(async () =>
            {
                user.FirstName = model.FirstName.Trim();
                user.LastName = model.LastName.Trim();
                user.Identification = identification;
                user.Email = model.Email.Trim();
                user.UserName = model.UserName.Trim();
                user.UpdatedAt = DateTime.UtcNow;

                EnsureIdentitySuccess(
                    await _userManager.UpdateAsync(user));

                if (!string.IsNullOrEmpty(model.Password))
                {
                    var token = await _userManager
                        .GeneratePasswordResetTokenAsync(user);

                    EnsureIdentitySuccess(
                        await _userManager.ResetPasswordAsync(
                            user, token, model.Password));
                }

                await InvalidateRecoveryTokensAsync(user.Id);

                EnsureIdentitySuccess(
                    await _userManager.UpdateSecurityStampAsync(user));

                if (model.AdditionalBalance > 0)
                {
                    var account = await _context.SavingsAccounts
                        .SingleOrDefaultAsync(x =>
                            x.UserId == user.Id &&
                            x.Type == AccountType.Principal &&
                            x.Status == ProductStatus.Active);

                    if (account == null)
                        throw new InvalidOperationException(
                            "El cliente no tiene una cuenta principal activa.");

                    var previousBalance = account.Balance;

                    if (previousBalance + model.AdditionalBalance
                        > 9999999999999999.99m)
                    {
                        throw new InvalidOperationException(
                            "El balance excede el limite permitido.");
                    }

                    account.Balance += model.AdditionalBalance;
                    account.UpdatedAt = DateTime.UtcNow;

                    _context.Transactions.Add(new Transaction
                    {
                        SavingsAccountId = account.Id,
                        PerformedByUserId = performedByUserId,

                        Amount = model.AdditionalBalance,
                        PreviousBalance = previousBalance,
                        NewBalance = account.Balance,

                        Type = TransactionType.Credit,
                        Operation = OperationType.AdministrativeCredit,
                        Status = TransactionStatus.Approved,

                        Origin = "ADMINISTRACION",
                        Beneficiary = account.AccountNumber,
                        Description = "Monto adicional administrativo"
                    });
                }
            });
        }
        catch (DbUpdateException)
        {
            return "No fue posible guardar los cambios. Intente nuevamente.";
        }
        catch (InvalidOperationException ex)
        {
            return ex.Message;
        }

        return null;
    }

    public async Task<string?> ChangeStatusAsync(
        string id,
        bool isActive,
        string performedByUserId, bool allowCommerce = false)
    {
        if (id == performedByUserId)
            return "No puede modificar el estado de su propia cuenta.";

        var user = await _userManager.FindByIdAsync(id);

        if (user == null)
            return "El usuario seleccionado no existe.";

        var roles = await _userManager.GetRolesAsync(user);

        if (roles.Contains("Comercio") && !allowCommerce)
            return "Este usuario no puede administrarse desde este modulo.";

        try
        {
            await _unitOfWork.ExecuteInTransactionAsync(async () =>
            {
                if (isActive && roles.Contains("Comercio"))
                {
                    var commerceActive = await _context.Commerces
                        .AnyAsync(x =>
                            x.Id == user.CommerceId &&
                            x.IsActive);

                    if (!commerceActive)
                        throw new InvalidOperationException(
                            "El comercio asociado debe estar activo.");
                }

                user.IsAdministrativelyDisabled = !isActive;
                user.IsPasswordRecoveryPending = false;
                user.IsActive = isActive;
                user.UpdatedAt = DateTime.UtcNow;

                if (isActive)
                    user.EmailConfirmed = true;

                var pendingTokens = await _context.AccountTokens
                    .Where(x => x.UserId == id && !x.IsUsed)
                    .ToListAsync();

                foreach (var token in pendingTokens)
                {
                    token.IsUsed = true;
                    token.UsedAt = DateTime.UtcNow;
                }

                EnsureIdentitySuccess(
                    await _userManager.UpdateSecurityStampAsync(user));
            });
        }
        catch (DbUpdateException)
        {
            return "No fue posible modificar el estado.";
        }
        catch (InvalidOperationException ex)
        {
            return ex.Message;
        }

        return null;
    }

    private async Task InvalidateRecoveryTokensAsync(string userId)
    {
        var tokens = await _context.AccountTokens
            .Where(x => x.UserId == userId &&
                        x.Type == TokenType.PasswordReset &&
                        !x.IsUsed)
            .ToListAsync();

        foreach (var token in tokens)
        {
            token.IsUsed = true;
            token.UsedAt = DateTime.UtcNow;
        }
    }
}



