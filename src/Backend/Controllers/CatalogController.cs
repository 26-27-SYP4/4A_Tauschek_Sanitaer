using Backend.Services;
using Microsoft.AspNetCore.Mvc;

namespace Backend.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CatalogController : ControllerBase
{
    private readonly ICatalogService _catalogService;

    public CatalogController(ICatalogService catalogService)
    {
        _catalogService = catalogService;
    }

    [HttpGet("current")]
    public async Task<IActionResult> GetCurrentVersion()
    {
        var version = await _catalogService.GetPublishedVersionAsync();
        if (version is null)
            return NotFound(new { message = "Keine veröffentlichte Katalogversion vorhanden." });

        return Ok(new
        {
            version.Id,
            version.VersionNumber,
            version.Status,
            version.PublishedAt
        });
    }
}
