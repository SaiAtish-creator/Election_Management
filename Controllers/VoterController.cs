using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/voters")]
public class VoterController : ControllerBase
{
    [HttpPost("register")]
    public IActionResult Register(VoterRegistrationDto dto) { }

    [HttpPut("{id}/verify")]
    public IActionResult Verify(int id) { }
}
