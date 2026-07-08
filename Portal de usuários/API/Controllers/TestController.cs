using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Portal_de_Usuarios.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TestController : ControllerBase
{
    // publico (sem token)
    [AllowAnonymous]
    [HttpGet("public")]
    public IActionResult Public()
    {
        return Ok("Endpoint público");
    }

    //jwt (com token)
    [Authorize]
    [HttpGet("private")]
    public IActionResult Private()
    {
        return Ok("Token válido");
    }

    //Precisa de role Admin
    [Authorize(Roles = "Admin")]
    [HttpGet("admin")]
    public IActionResult Admin()
    {
        return Ok("Acesso de Admin ");
    }

}
