using Heizungskonfigurator.Context;
using Microsoft.AspNetCore.Mvc;

namespace Backend.Controllers;

[ApiController]
[Route("api/[controller]")]
public class HealthController : ControllerBase
{
    private readonly HeizungskonfiguratorContext _db;

    public HealthController(HeizungskonfiguratorContext db)
    {
        _db = db;
    }

    [HttpGet]
    public async Task<IActionResult> Get()
    {
        var canConnect = await _db.Database.CanConnectAsync();
        return Ok(new { status = canConnect ? "healthy" : "unhealthy" });
    }
}
