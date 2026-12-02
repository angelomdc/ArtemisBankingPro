using ABP.Application.DTOs.Account;
using ABP.Application.Exceptions;
using ABP.Application.Interfaces.Services;
using ABP.Infrastructure.Identity;
using ABP.Persistence.Contexts;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace ABP.Persistence.Services;

public class ApiAuthenticationService : IApiAuthenticationService
{
    private readonly UserManager<ApplicationUser> _users;
    private readonly SignInManager<ApplicationUser> _signInManager;
    private readonly IJwtService _jwt;
    private readonly ApplicationDbContext _context;

    public ApiAuthenticationService(
        UserManager<ApplicationUser> users,
        SignInManager<ApplicationUser> signInManager,
        IJwtService jwt,
        ApplicationDbContext context)
    {
        _users = users;
        _signInManager = signInManager;
        _jwt = jwt;
        _context = context;
    }

    public async Task<AuthenticationResponse> LoginAsync(
        string userName,
        string password)
    {
        var user = await _users.FindByNameAsync(
            userName.Trim());

        if (user == null)
        {
            throw new AuthenticationFailedException(
                "Los datos de acceso son invalidos.");
        }

        var result = await _signInManager.CheckPasswordSignInAsync(
            user, password, lockoutOnFailure: true);

        if (!result.Succeeded)
        {
            throw new AuthenticationFailedException(
                "Los datos de acceso son invalidos.");
        }

        if (!user.IsActive)
        {
            throw new AuthenticationFailedException(
                "Su cuenta se encuentra inactiva. Debe activar su cuenta antes de iniciar sesion.");
        }

        var roles = await _users.GetRolesAsync(user);

        if (roles.Count != 1 ||
            (roles[0] != "Administrador" &&
             roles[0] != "Comercio"))
        {
            throw new ForbiddenException(
                "Este usuario no tiene permisos para utilizar la API.");
        }

        var role = roles[0];

        if (role == "Comercio")
        {
            if (!user.CommerceId.HasValue ||
                !await _context.Commerces.AnyAsync(x =>
                    x.Id == user.CommerceId.Value &&
                    x.IsActive))
            {
                throw new AuthenticationFailedException(
                    "El comercio asociado no se encuentra activo.");
            }
        }

        var stamp = await _users.GetSecurityStampAsync(user);

        return _jwt.GenerateToken(
            user.Id,
            user.UserName ?? "",
            user.Email ?? "",
            role,
            stamp,
            user.CommerceId);
    }
}
