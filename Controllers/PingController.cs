using Microsoft.AspNetCore.Mvc;

namespace CollisionB.Controllers;

[ApiController]
[Route("b")]
public class PingController : ControllerBase
{
    [HttpGet("ping")]
    public IActionResult Ping()
    {
        return Ok("pong from b");
    }

    [HttpPost("echo")]
    public IActionResult Echo([FromBody] string message)
    {
        return Ok(message); //Test comment
    }
}
