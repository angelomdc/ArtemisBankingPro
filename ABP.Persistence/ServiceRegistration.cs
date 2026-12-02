using ABP.Persistence.Services;
using ABP.Application.Interfaces.Repositories;
using ABP.Application.Interfaces.Services;
using ABP.Application.Services;
using ABP.Persistence.Contexts;
using ABP.Persistence.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace ABP.Persistence;

public static class ServiceRegistration
{
    public static IServiceCollection AddPersistence(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddDbContext<ApplicationDbContext>(options =>
            options.UseSqlServer(
                configuration.GetConnectionString("DefaultConnection")
                ?? throw new InvalidOperationException(
                    "DefaultConnection is missing.")));

        services.AddScoped(
            typeof(IGenericRepository<>),
            typeof(GenericRepository<>));

        services.AddScoped(
            typeof(IGenericService<>),
            typeof(GenericService<>));

        services.AddScoped<IUnitOfWork, UnitOfWork>();

        services.AddScoped<IAccountTokenService, AccountTokenService>();

        services.AddScoped<IPasswordRecoveryService, PasswordRecoveryService>();

        services.AddScoped<IAccountActivationService, AccountActivationService>();

        services.AddScoped<IUserService, UserService>();

        services.AddScoped<IApiAuthenticationService, ApiAuthenticationService>();

        services.AddScoped<IApiAccountService, ApiAccountService>();

        return services;
    }
}






