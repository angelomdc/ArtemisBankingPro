using System.Security.Claims;
using ABP.Application.DTOs.Users;
using ABP.Application.ViewModels.Users;
using Microsoft.AspNetCore.Mvc;

namespace ABP.WebApp.Controllers;

public partial class UsersController
{
    [HttpGet]
    public IActionResult Create()
    {
        return View(new CreateUserViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(
        CreateUserViewModel model,
        [FromServices] IConfiguration configuration)
    {
        if (!ModelState.IsValid)
            return View(model);

        var dto = new CreateUserDto
        {
            FirstName = model.FirstName,
            LastName = model.LastName,
            Identification = model.Identification,
            Email = model.Email,
            UserName = model.UserName,
            Password = model.Password,
            ConfirmPassword = model.ConfirmPassword,
            Role = model.Role,
            InitialBalance = model.InitialBalance ?? 0
        };

        var currentUserId =
            User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (string.IsNullOrEmpty(currentUserId))
            return Forbid();

        var baseUrl = configuration["PublicBaseUrl"]
            ?? throw new InvalidOperationException(
                "PublicBaseUrl is missing.");

        var result = await _users.CreateAsync(
            dto, currentUserId, baseUrl);

        if (!result.Succeeded)
        {
            ModelState.AddModelError(
                string.Empty,
                result.Error ?? "No fue posible crear el usuario.");

            return View(model);
        }

        TempData["Success"] =
            "Usuario creado correctamente.";

        if (result.Warning != null)
            TempData["Warning"] = result.Warning;

        return RedirectToAction(nameof(Index));
    }
}
