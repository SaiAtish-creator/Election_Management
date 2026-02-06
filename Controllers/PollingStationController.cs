using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/polling-stations")]
public class PollingStationController : ControllerBase
{
    [HttpGet]
    public IActionResult GetByConstituency(int constituencyId) { }

    [HttpPost]
    public IActionResult Create(PollingStationDto dto) { }
}
