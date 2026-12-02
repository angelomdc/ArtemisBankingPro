using Microsoft.AspNetCore.RateLimiting;
using ABP.Application.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ABP.WebApp.Controllers;

public partial class AccountController
{
    [HttpGet]
    [AllowAnonymous]
    public IActionResult Activate(string? token)
    {
        Response.Headers["Cache-Control"] = "no-store";
        Response.Headers["Referrer-Policy"] = "no-referrer";

        if (string.IsNullOrWhiteSpace(token))
        {
            ViewBag.Error =
                "El enlace de activación no es válido.";

            return View("Activate");
        }

        ViewBag.Token = token;

        return View("Activate");
    }

    [HttpPost]
    [EnableRateLimiting("Activation")]
    [ActionName("Activate")]
    [AllowAnonymous]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ActivateAccount(
        string token,
        [FromServices] IAccountActivationService activation)
    {
        Response.Headers["Cache-Control"] = "no-store";
        Response.Headers["Referrer-Policy"] = "no-referrer";

        var error = await activation.ActivateAsync(token);

        if (error != null)
        {
            ViewBag.Error = error;

            return View("Activate");
        }

        await _signInManager.SignOutAsync();

        TempData["Success"] =
            "Su cuenta ha sido activada correctamente. Ya puede iniciar sesión.";

        return RedirectToAction(nameof(Login));
    }
}

