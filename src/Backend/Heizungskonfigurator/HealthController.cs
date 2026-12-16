using Microsoft.AspNetCore.Mvc;

namespace Heizungskonfigurator;

[ApiController]
[Route("api/health")]
public sealed class HealthController : ControllerBase
{
    [HttpGet]
    [EndpointSummary("Prüft die Erreichbarkeit der API ohne Datenbankzugriff.")]
    public ApiStatus Get() => new("ok");
}

public sealed record ApiStatus(string Status);
