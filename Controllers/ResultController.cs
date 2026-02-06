using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/results")]
public class ResultController : ControllerBase
{
    [HttpPost("compute/{electionId}")]
    public IActionResult ComputeResults(int electionId) { }
}
