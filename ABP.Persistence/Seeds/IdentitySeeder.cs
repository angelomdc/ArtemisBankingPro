using ABP.Domain.Entities;
using ABP.Domain.Enums;
using ABP.Infrastructure.Identity;
using ABP.Persistence.Contexts;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace ABP.Persistence.Seeds;

public static class IdentitySeeder
{
    public static async Task SeedAsync(
        IServiceProvider serviceProvider)
    {
        using var scope = serviceProvider.CreateScope();

        var roleManager = scope.ServiceProvider
            .GetRequiredService<RoleManager<IdentityRole>>();

        var userManager = scope.ServiceProvider
            .GetRequiredService<UserManager<ApplicationUser>>();

        var context = scope.ServiceProvider
            .GetRequiredService<ApplicationDbContext>();

        var configuration = scope.ServiceProvider
            .GetRequiredService<IConfiguration>();

        foreach (var role in Enum.GetNames<Roles>())
        {
            if (!await roleManager.RoleExistsAsync(role))
            {
                EnsureSuccess(await roleManager.CreateAsync(
                    new IdentityRole(role)));
            }
        }

        var password = configuration["Seed:Password"]
            ?? throw new InvalidOperationException(
                "Seed password is missing.");

        await CreateUserAsync(
            userManager, "admin", "admin@abp.test",
            "Default", "Administrator",
            "00100000001", "Administrador", password);

        await CreateUserAsync(
            userManager, "cajero", "cajero@abp.test",
            "Default", "Cashier",
            "00100000002", "Cajero", password);

        var client = await CreateUserAsync(
            userManager, "cliente", "cliente@abp.test",
            "Default", "Client",
            "00100000003", "Cliente", password);

        if (!await context.SavingsAccounts.AnyAsync(x =>
            x.UserId == client.Id &&
            x.Type == AccountType.Principal))
        {
            string accountNumber;

            do
            {
                accountNumber = System.Security.Cryptography
                    .RandomNumberGenerator
                    .GetInt32(100000000, 1000000000)
                    .ToString();
            }
            while (await context.SavingsAccounts.AnyAsync(
                x => x.AccountNumber == accountNumber));

            context.SavingsAccounts.Add(new SavingsAccount
            {
                AccountNumber = accountNumber,
                UserId = client.Id,
                Balance = 0,
                Type = AccountType.Principal,
                Status = ProductStatus.Active
            });

            await context.SaveChangesAsync();
        }
    }

    private static async Task<ApplicationUser> CreateUserAsync(
        UserManager<ApplicationUser> userManager,
        string username,
        string email,
        string firstName,
        string lastName,
        string identification,
        string role,
        string password)
    {
        var user = await userManager.FindByNameAsync(username);

        if (user == null)
        {
            user = new ApplicationUser
            {
                UserName = username,
                Email = email,
                FirstName = firstName,
                LastName = lastName,
                Identification = identification,
                EmailConfirmed = true,
                IsActive = true
            };

            EnsureSuccess(
                await userManager.CreateAsync(user, password));
        }

        if (!await userManager.IsInRoleAsync(user, role))
        {
            EnsureSuccess(
                await userManager.AddToRoleAsync(user, role));
        }

        return user;
    }

    private static void EnsureSuccess(IdentityResult result)
    {
        if (!result.Succeeded)
        {
            throw new InvalidOperationException(
                string.Join("; ",
                    result.Errors.Select(x => x.Description)));
        }
    }
}
