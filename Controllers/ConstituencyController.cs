using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/constituencies")]
public class ConstituencyController : ControllerBase
{
    [HttpGet]
    public IActionResult GetByDistrict(int districtId) { }

    [HttpPost]
    public IActionResult Create(ConstituencyDto dto) { }
}
