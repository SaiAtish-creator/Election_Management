using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/districts")]
public class DistrictController : ControllerBase
{
    [HttpGet]
    public IActionResult GetByState(int stateId) { }

    [HttpPost]
    public IActionResult Create(DistrictDto dto) { }
}
