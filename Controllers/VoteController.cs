using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/votes")]
public class VoteController : ControllerBase
{
    [HttpPost("cast")]
    public IActionResult CastVote(CastVoteDto dto) { }
}
