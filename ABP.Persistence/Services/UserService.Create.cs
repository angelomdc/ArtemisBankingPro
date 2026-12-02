using ABP.Application.DTOs.Users;
using ABP.Domain.Entities;
using ABP.Domain.Enums;
using ABP.Infrastructure.Identity;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Microsoft.Data.SqlClient;
using System.Security.Cryptography;
using System.ComponentModel.DataAnnotations;

namespace ABP.Persistence.Services;

public partial class UserService
{
    public async Task<CreateUserResult> CreateAsync(
        CreateUserDto model,
        string performedByUserId,
        string baseUrl)
    {
        var allowedRoles = new[]
        {
            "Administrador", "Cajero", "Cliente", "Comercio"
        };

        if (!allowedRoles.Contains(model.Role))
            return Failure("El tipo de usuario no es valido.");

        if (string.IsNullOrWhiteSpace(model.FirstName) ||
            string.IsNullOrWhiteSpace(model.LastName) ||
            string.IsNullOrWhiteSpace(model.Identification) ||
            string.IsNullOrWhiteSpace(model.Email) ||
            string.IsNullOrWhiteSpace(model.UserName) ||
            string.IsNullOrWhiteSpace(model.Password))
        {
            return Failure("Complete todos los campos requeridos.");
        }

        if (model.FirstName.Length > 100 ||
            model.LastName.Length > 100 ||
            model.Identification.Length > 20 ||
            model.Email.Length > 256 ||
            model.UserName.Length > 100)
        {
            return Failure("Uno de los campos excede la longitud permitida.");
        }

        if (!new EmailAddressAttribute().IsValid(model.Email))
            return Failure("El correo electronico no es valido.");

        if (model.Password != model.ConfirmPassword)
            return Failure("Las contrasenas deben coincidir.");

        if (model.InitialBalance < 0 ||
            model.InitialBalance > 9999999999999999.99m ||
            decimal.Round(model.InitialBalance, 2)
                != model.InitialBalance)
        {
            return Failure("El monto inicial no es valido.");
        }

        var requiresAccount =
            model.Role == "Cliente" ||
            model.Role == "Comercio";

        if (!requiresAccount && model.InitialBalance != 0)
            return Failure("El monto inicial no aplica para este rol.");

        if (model.Role == "Comercio")
        {
            if (!model.SendTokenOnly || !model.CommerceId.HasValue)
                return Failure("Debe indicar un comercio valido.");

            if (!await _context.Commerces.AnyAsync(
                x => x.Id == model.CommerceId.Value))
            {
                return Failure("El comercio indicado no existe.", 404);
            }

            if (await _context.Users.AnyAsync(
                x => x.CommerceId == model.CommerceId))
            {
                return Failure(
                    "El comercio ya tiene un usuario asociado.", 409);
            }
        }
        else if (model.CommerceId.HasValue)
        {
            return Failure("Este rol no admite un comercio asociado.");
        }

        var identification = model.Identification
            .Trim().Replace("-", "").Replace(" ", "");

        if (string.IsNullOrWhiteSpace(identification))
            return Failure("La cedula es requerida.");

        if (await _context.Users.AnyAsync(
            x => x.Identification == identification))
        {
            return Failure("La cedula ya esta registrada.", 409);
        }

        if (await _userManager.FindByEmailAsync(
            model.Email.Trim()) != null)
        {
            return Failure("El correo ya esta registrado.", 409);
        }

        if (await _userManager.FindByNameAsync(
            model.UserName.Trim()) != null)
        {
            return Failure("El nombre de usuario ya esta registrado.", 409);
        }

        var user = new ApplicationUser
        {
            FirstName = model.FirstName.Trim(),
            LastName = model.LastName.Trim(),
            Identification = identification,
            Email = model.Email.Trim(),
            UserName = model.UserName.Trim(),
            CommerceId = model.CommerceId,
            IsActive = false,
            EmailConfirmed = false
        };

        string activationToken = string.Empty;

        try
        {
            await _unitOfWork.ExecuteInTransactionAsync(async () =>
            {
                var createResult = await _userManager.CreateAsync(
                    user, model.Password);

                if (createResult.Errors.Any(x =>
                    x.Code == "DuplicateUserName" ||
                    x.Code == "DuplicateEmail"))
                {
                    throw new UserCreationConflictException(
                        "El usuario o correo ya esta registrado.");
                }

                EnsureIdentitySuccess(createResult);

                EnsureIdentitySuccess(
                    await _userManager.AddToRoleAsync(
                        user, model.Role));

                if (requiresAccount)
                {
                    var accountNumber =
                        await GenerateAccountNumberAsync();

                    var account = new SavingsAccount
                    {
                        AccountNumber = accountNumber,
                        UserId = user.Id,
                        Type = AccountType.Principal,
                        Status = ProductStatus.Active,
                        Balance = model.InitialBalance
                    };

                    _context.SavingsAccounts.Add(account);

                    if (model.InitialBalance > 0)
                    {
                        _context.Transactions.Add(new Transaction
                        {
                            SavingsAccount = account,
                            PerformedByUserId = performedByUserId,

                            Amount = model.InitialBalance,
                            PreviousBalance = 0,
                            NewBalance = model.InitialBalance,

                            Type = TransactionType.Credit,
                            Operation = OperationType.InitialBalance,
                            Status = TransactionStatus.Approved,

                            Origin = "ADMINISTRACION",
                            Beneficiary = accountNumber,
                            Description = "Balance inicial"
                        });
                    }
                }

                activationToken =
                    await _activation.GenerateAsync(user.Id);
            });
        }
        catch (UserCreationConflictException ex)
        {
            return Failure(ex.Message, 409);
        }
        catch (DbUpdateException ex)
            when (ex.InnerException is SqlException sql &&
                  (sql.Number == 2601 || sql.Number == 2627))
        {
            return Failure(
                "Existe un conflicto con un registro unico.", 409);
        }
        catch (DbUpdateException)
        {
            return Failure("No fue posible crear el usuario.");
        }
        catch (InvalidOperationException ex)
        {
            return Failure(ex.Message);
        }

        try
        {
            await _activation.SendAsync(
                user.Id,
                activationToken,
                baseUrl,
                model.SendTokenOnly);
        }
        catch (Exception)
        {
            _logger.LogWarning(
                "Activation email failed for user {UserId}.",
                user.Id);

            return new CreateUserResult
            {
                Succeeded = true,
                StatusCode = 201,
                UserId = user.Id,
                Warning = "Usuario creado, pero no se pudo enviar el correo."
            };
        }

        return new CreateUserResult
        {
            Succeeded = true,
            StatusCode = 201,
            UserId = user.Id
        };
    }

    private async Task<string> GenerateAccountNumberAsync()
    {
        string number;

        do
        {
            number = RandomNumberGenerator
                .GetInt32(0, 1000000000)
                .ToString("D9");
        }
        while (
            await _context.SavingsAccounts.AnyAsync(
                x => x.AccountNumber == number) ||
            await _context.Loans.AnyAsync(
                x => x.LoanNumber == number));

        return number;
    }

    private static CreateUserResult Failure(
        string error, int statusCode = 400)
    {
        return new CreateUserResult
        {
            Succeeded = false,
            StatusCode = statusCode,
            Error = error
        };
    }

    private static void EnsureIdentitySuccess(
        IdentityResult result)
    {
        if (!result.Succeeded)
        {
            throw new InvalidOperationException(
                string.Join(" ",
                    result.Errors.Select(x => x.Description)));
        }
    }

    private sealed class UserCreationConflictException
        : Exception
    {
        public UserCreationConflictException(string message)
            : base(message)
        {
        }
    }
}
