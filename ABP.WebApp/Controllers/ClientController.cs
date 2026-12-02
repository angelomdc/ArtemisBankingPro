using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ABP.WebApp.Controllers;

[Authorize(Roles = "Cliente")]
public class ClientController : Controller
{
    public IActionResult Index()
    {
        return View();
    }
}
