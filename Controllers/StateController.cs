using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/states")]
public class StateController : ControllerBase
{
    [HttpGet]
    public IActionResult GetAll() { }

    [HttpPost]
    public IActionResult Create(StateDto dto) { }
}
