using Microsoft.AspNetCore.Mvc;

namespace lovehub_backend.Controllers.v1;

[ApiController]
[Route("api/v1/auth")]
public class AuthController : ControllerBase
{
    [HttpPost("login")]
    public IActionResult Login()
    {
        return Ok(new
        {
            Version = "v1",
            Data = new
            {
                testing = "test"
            }
        });
    }
}