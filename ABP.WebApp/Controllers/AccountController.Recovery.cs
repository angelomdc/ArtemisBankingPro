using Microsoft.AspNetCore.RateLimiting;
using ABP.Application.Interfaces.Services;
using ABP.Application.ViewModels.Account;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ABP.WebApp.Controllers;

public partial class AccountController
{
    [HttpGet]
    [AllowAnonymous]
    public IActionResult ForgotPassword()
    {
        if (User.Identity?.IsAuthenticated == true)
            return RedirectToRoleHome();

        return View(new ForgotPasswordViewModel());
    }

    [HttpPost]
    [EnableRateLimiting("Recovery")]
    [AllowAnonymous]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ForgotPassword(
        ForgotPasswordViewModel model,
        [FromServices] IPasswordRecoveryService recovery,
        [FromServices] IConfiguration configuration)
    {
        if (User.Identity?.IsAuthenticated == true)
            return RedirectToRoleHome();

        if (!ModelState.IsValid)
            return View(model);

        var user = await _userManager.FindByNameAsync(
            model.UserName);

        if (user != null)
        {
            var roles = await _userManager.GetRolesAsync(user);

            if (roles.Contains("Comercio") ||
                !roles.Any(r => r == "Administrador" ||
                                r == "Cajero" ||
                                r == "Cliente"))
            {
                ModelState.AddModelError(
                    string.Empty,
                    "Este usuario no tiene permisos para acceder a la aplicación web.");

                return View(model);
            }
        }

        var baseUrl = configuration["PublicBaseUrl"]
            ?? throw new InvalidOperationException(
                "PublicBaseUrl is missing.");

        var error = await recovery.RequestAsync(
            model.UserName, baseUrl);

        if (error != null)
        {
            ModelState.AddModelError(string.Empty, error);
            return View(model);
        }

        TempData["Success"] =
            "Se ha enviado un enlace de restablecimiento de contraseña al correo electrónico registrado.";

        return RedirectToAction(nameof(Login));
    }

    [HttpGet]
    [AllowAnonymous]
    public async Task<IActionResult> ResetPassword(
        string? token,
        [FromServices] IPasswordRecoveryService recovery)
    {
        Response.Headers["Referrer-Policy"] = "no-referrer";
        Response.Headers["Cache-Control"] = "no-store";

        var error = await recovery.ValidateAsync(
            token ?? string.Empty);

        if (error != null)
        {
            ViewBag.Error = error;
            return View(new ResetPasswordViewModel());
        }

        return View(new ResetPasswordViewModel
        {
            Token = token!
        });
    }

    [HttpPost]
    [EnableRateLimiting("Recovery")]
    [AllowAnonymous]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ResetPassword(
        ResetPasswordViewModel model,
        [FromServices] IPasswordRecoveryService recovery)
    {
        Response.Headers["Referrer-Policy"] = "no-referrer";
        Response.Headers["Cache-Control"] = "no-store";

        if (!ModelState.IsValid)
            return View(model);

        var error = await recovery.ResetAsync(
            model.Token, model.Password);

        if (error != null)
        {
            ModelState.AddModelError(string.Empty, error);
            return View(model);
        }

        await _signInManager.SignOutAsync();

        TempData["Success"] =
            "Su contraseña ha sido restablecida correctamente. Ya puede iniciar sesión.";

        return RedirectToAction(nameof(Login));
    }
}

