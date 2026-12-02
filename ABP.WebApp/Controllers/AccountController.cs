using Microsoft.AspNetCore.RateLimiting;
using ABP.Application.ViewModels.Account;
using ABP.Infrastructure.Identity;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace ABP.WebApp.Controllers;

[Authorize]
public partial class AccountController : Controller
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly SignInManager<ApplicationUser> _signInManager;

    public AccountController(
        UserManager<ApplicationUser> userManager,
        SignInManager<ApplicationUser> signInManager)
    {
        _userManager = userManager;
        _signInManager = signInManager;
    }

    [HttpGet]
    [AllowAnonymous]
    public IActionResult Login(string? returnUrl = null)
    {
        if (User.Identity?.IsAuthenticated == true)
        {
            return RedirectToRoleHome();
        }

        if (!string.IsNullOrEmpty(returnUrl))
        {
            ViewBag.Message =
                "No tiene permiso para acceder a esta sección.";
        }

        return View(new LoginViewModel());
    }

    [HttpPost]
    [EnableRateLimiting("Login")]
    [AllowAnonymous]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(LoginViewModel model)
    {
        if (!ModelState.IsValid)
            return View(model);

        var user = await _userManager.FindByNameAsync(
            model.UserName);

        if (user == null)
        {
            ModelState.AddModelError(
                string.Empty,
                "Los datos de acceso son inválidos.");

            return View(model);
        }

        var result = await _signInManager.CheckPasswordSignInAsync(
            user, model.Password, lockoutOnFailure: true);

        if (!result.Succeeded)
        {
            ModelState.AddModelError(
                string.Empty,
                "Los datos de acceso son inválidos.");

            return View(model);
        }

        if (!user.IsActive)
        {
            ModelState.AddModelError(
                string.Empty,
                "Su cuenta se encuentra inactiva. Debe activar su cuenta mediante el enlace enviado a su correo electrónico registrado para poder acceder al sistema.");

            return View(model);
        }

        var roles = await _userManager.GetRolesAsync(user);

        var allowedRoles = new[]
        {
            "Administrador",
            "Cajero",
            "Cliente"
        };

        if (!roles.Any(r => allowedRoles.Contains(r)) ||
            roles.Contains("Comercio"))
        {
            ModelState.AddModelError(
                string.Empty,
                "Este usuario no tiene permisos para acceder a la aplicación web.");

            return View(model);
        }

        await _signInManager.SignInAsync(
            user, isPersistent: false);

        if (roles.Contains("Administrador"))
            return RedirectToAction("Index", "Admin");

        if (roles.Contains("Cajero"))
            return RedirectToAction("Index", "Cashier");

        return RedirectToAction("Index", "Client");
    }

    [HttpPost]
    [EnableRateLimiting("Login")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Logout()
    {
        await _signInManager.SignOutAsync();

        return RedirectToAction(nameof(Login));
    }

    [HttpGet]
    [AllowAnonymous]
    public IActionResult AccessDenied()
    {
        return View();
    }

    [HttpGet]
    public IActionResult GoHome()
    {
        return RedirectToRoleHome();
    }

    private IActionResult RedirectToRoleHome()
    {
        if (User.IsInRole("Administrador"))
            return RedirectToAction("Index", "Admin");

        if (User.IsInRole("Cajero"))
            return RedirectToAction("Index", "Cashier");

        if (User.IsInRole("Cliente"))
            return RedirectToAction("Index", "Client");

        return RedirectToAction(nameof(AccessDenied));
    }
}


