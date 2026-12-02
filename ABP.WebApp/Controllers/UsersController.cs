using System.Security.Claims;
using ABP.Application.Interfaces.Services;
using ABP.Application.ViewModels.Users;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ABP.WebApp.Controllers;

[Authorize(Roles = "Administrador")]
public partial class UsersController : Controller
{
    private readonly IUserService _users;

    public UsersController(IUserService users)
    {
        _users = users;
    }

    [HttpGet]
    public async Task<IActionResult> Index(
        int page = 1,
        string? role = null)
    {
        var allowedRoles = new[]
        {
            "Administrador",
            "Cajero",
            "Cliente"
        };

        if (!string.IsNullOrWhiteSpace(role) &&
            !allowedRoles.Contains(role))
        {
            role = null;
        }

        var result = await _users.GetAllAsync(
            page, 20, role);

        var model = new UserListViewModel
        {
            Role = role,
            Users = result,
            CurrentUserId = User.FindFirstValue(
                ClaimTypes.NameIdentifier) ?? ""
        };

        return View(model);
    }
}
