using Microsoft.AspNetCore.Mvc;

namespace ReferenceService.Controllers;

/// <summary>A controller action next to the minimal API endpoint, so both styles are tested.</summary>
[ApiController]
[Route("controller/ping")]
public sealed class PingController : ControllerBase
{
    /// <summary>Answers with the source of the response.</summary>
    [HttpGet]
    public IActionResult Get() => Ok(new { source = "controller" });
}
