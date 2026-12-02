using ABP.Domain.Entities;
using ABP.Domain.Enums;
using ABP.Infrastructure.Identity;
using ABP.Persistence.Contexts;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System.Security.Cryptography;

namespace ABP.Persistence.Seeds;

public static class CommerceSeeder
{
    public static async Task SeedAsync(
        IServiceProvider serviceProvider)
    {
        using var scope = serviceProvider.CreateScope();

        var context = scope.ServiceProvider
            .GetRequiredService<ApplicationDbContext>();

        var users = scope.ServiceProvider
            .GetRequiredService<UserManager<ApplicationUser>>();

        var roles = scope.ServiceProvider
            .GetRequiredService<RoleManager<IdentityRole>>();

        var configuration = scope.ServiceProvider
            .GetRequiredService<IConfiguration>();

        var password = configuration["Seed:Password"]
            ?? throw new InvalidOperationException(
                "Seed password is missing.");

        await using var transaction =
            await context.Database.BeginTransactionAsync();

        if (!await roles.RoleExistsAsync("Comercio"))
        {
            EnsureSuccess(await roles.CreateAsync(
                new IdentityRole("Comercio")));
        }

        var commerce = await context.Commerces
            .SingleOrDefaultAsync(x =>
                x.Rnc == "101000001");

        if (commerce == null)
        {
            commerce = new Commerce
            {
                Name = "Artemis Demo Store",
                Description = "Comercio de prueba para Hermes Pay",
                Email = "store@abp.test",
                PhoneNumber = "8095550100",
                Rnc = "101000001",
                IsActive = true
            };

            context.Commerces.Add(commerce);
            await context.SaveChangesAsync();
        }

        var user = await users.FindByNameAsync("comercio");

        if (user == null)
        {
            if (await context.Users.AnyAsync(x =>
                x.CommerceId == commerce.Id))
            {
                throw new InvalidOperationException(
                    "El comercio ya tiene un usuario asociado.");
            }

            user = new ApplicationUser
            {
                UserName = "comercio",
                FirstName = "Default",
                LastName = "Commerce",
                Identification = "00100000006",
                Email = "comercio@abp.test",
                EmailConfirmed = true,
                IsActive = true,
                CommerceId = commerce.Id
            };

            EnsureSuccess(
                await users.CreateAsync(user, password));

            EnsureSuccess(
                await users.AddToRoleAsync(user, "Comercio"));
        }
        else if (user.CommerceId != commerce.Id ||
                 !await users.IsInRoleAsync(user, "Comercio"))
        {
            throw new InvalidOperationException(
                "El usuario comercio existente tiene otra asociacion.");
        }

        if (!await context.SavingsAccounts.AnyAsync(x =>
            x.UserId == user.Id &&
            x.Type == AccountType.Principal))
        {
            string number;

            do
            {
                number = RandomNumberGenerator
                    .GetInt32(100000000, 1000000000)
                    .ToString();
            }
            while (
                await context.SavingsAccounts.AnyAsync(
                    x => x.AccountNumber == number) ||
                await context.Loans.AnyAsync(
                    x => x.LoanNumber == number));

            context.SavingsAccounts.Add(new SavingsAccount
            {
                UserId = user.Id,
                AccountNumber = number,
                Type = AccountType.Principal,
                Status = ProductStatus.Active,
                Balance = 0
            });

            await context.SaveChangesAsync();
        }

        await transaction.CommitAsync();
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
