using Microsoft.AspNetCore.Mvc;
using Presentation.Api.Controllers.Abstractions;

namespace Presentation.Api.Controllers;

public class PingController : ApiController
{
    [HttpGet("ping")]
    public async Task<IActionResult> Ping(CancellationToken cancellationToken)
    {
        return Ok("pong");
    }
}