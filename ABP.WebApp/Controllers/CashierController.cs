using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ABP.WebApp.Controllers;

[Authorize(Roles = "Cajero")]
public class CashierController : Controller
{
    public IActionResult Index()
    {
        return View();
    }
}
