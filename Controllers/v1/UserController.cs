using System.Threading.Tasks;
using lovehub_backend.Common;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace lovehub_backend.Controllers.v1;

[ApiController]
[Route("api/v1/users")]
public class UserController : ControllerBase
{
    [Authorize]
    [HttpGet("current-user")]
    public async Task<IActionResult> getCurrentUser()
    {
        return Ok(ApiResponse<object>.Ok(new { token = "test" }, "login successfull"));
    }
}
