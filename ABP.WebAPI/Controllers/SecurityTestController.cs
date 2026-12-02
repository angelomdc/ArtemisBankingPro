using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ABP.WebAPI.Controllers;

[ApiController]
[Route("api/security-test")]
public class SecurityTestController : ControllerBase
{
    [HttpGet("public")]
    [AllowAnonymous]
    public IActionResult Public()
    {
        return Ok(new
        {
            message = "API is running."
        });
    }

    [HttpGet("admin")]
    [Authorize(Roles = "Administrador")]
    public IActionResult Admin()
    {
        return Ok(new
        {
            message = "Administrator access granted."
        });
    }

    [HttpGet("commerce")]
    [Authorize(Roles = "Comercio")]
    public IActionResult Commerce()
    {
        return Ok(new
        {
            message = "Commerce access granted."
        });
    }
}
