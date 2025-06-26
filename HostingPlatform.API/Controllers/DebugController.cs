// Controllers/DebugController.cs

using Microsoft.AspNetCore.Mvc;

namespace HostingPlatform.API.Controllers
{
[ApiController]
[Route("api/[controller]")]
public class DebugController : ControllerBase
{
    [HttpGet("headers")]
    public IActionResult Headers()
        => Ok(Request.Headers
               .ToDictionary(h => h.Key, h => h.Value.ToString()));
}
}
