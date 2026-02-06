using Microsoft.AspNetCore.Mvc;

namespace ElectionManagementSystem.Controllers
{
    [ApiController]
    [Route("api/auth")]
    public class AuthController : Controller
    {
        [HttpPost("login")] public IActionResult Login(LoginDto dto) { }
        [HttpPost("logout")] public IActionResult Logout() { }
    }
}
