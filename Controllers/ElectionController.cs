using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/elections")]
public class ElectionController : ControllerBase
{
    [HttpPost]
    public IActionResult Create(ElectionDto dto) { }

    [HttpPut("{id}/status")]
    public IActionResult UpdateStatus(int id, string status) { }
}
