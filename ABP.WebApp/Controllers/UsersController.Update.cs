using System.Security.Claims;
using ABP.Application.DTOs.Users;
using ABP.Application.ViewModels.Users;
using Microsoft.AspNetCore.Mvc;

namespace ABP.WebApp.Controllers;

public partial class UsersController
{
    [HttpGet]
    public async Task<IActionResult> Edit(string id)
    {
        var currentId = User.FindFirstValue(
            ClaimTypes.NameIdentifier);

        if (id == currentId)
            return Forbid();

        var user = await _users.GetByIdAsync(id);

        if (user == null)
            return NotFound();

        if (user.Role == "Comercio")
            return Forbid();

        return View(new EditUserViewModel
        {
            Id = user.Id,
            FirstName = user.FirstName,
            LastName = user.LastName,
            Identification = user.Identification,
            Email = user.Email,
            UserName = user.UserName,
            Role = user.Role
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(EditUserViewModel model)
    {
        var currentId = User.FindFirstValue(
            ClaimTypes.NameIdentifier);

        if (string.IsNullOrEmpty(currentId) ||
            model.Id == currentId)
        {
            return Forbid();
        }

        var user = await _users.GetByIdAsync(model.Id);

        if (user == null)
            return NotFound();

        if (user.Role == "Comercio")
            return Forbid();

        model.Role = user.Role;
        ModelState.Remove(nameof(model.Role));

        if (!ModelState.IsValid)
            return View(model);

        var error = await _users.UpdateAsync(
            new EditUserDto
            {
                Id = model.Id,
                FirstName = model.FirstName,
                LastName = model.LastName,
                Identification = model.Identification,
                Email = model.Email,
                UserName = model.UserName,
                Password = model.Password,
                ConfirmPassword = model.ConfirmPassword,
                AdditionalBalance = model.AdditionalBalance ?? 0
            },
            currentId);

        if (error != null)
        {
            ModelState.AddModelError(string.Empty, error);
            return View(model);
        }

        TempData["Success"] =
            "Usuario actualizado correctamente.";

        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ChangeStatus(
        string id, bool isActive)
    {
        var currentId = User.FindFirstValue(
            ClaimTypes.NameIdentifier);

        if (string.IsNullOrEmpty(currentId))
            return Forbid();

        var error = await _users.ChangeStatusAsync(
            id, isActive, currentId);

        if (error != null)
            TempData["Warning"] = error;
        else
            TempData["Success"] =
                "Estado del usuario actualizado correctamente.";

        return RedirectToAction(nameof(Index));
    }
}
