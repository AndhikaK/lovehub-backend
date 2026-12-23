using System.Threading.Tasks;
using lovehub_backend.Common;
using lovehub_backend.Common.Extensions;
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
        var userId = User.GetUserId();
        return Ok(ApiResponse<object>.Ok(new { userId }, "login successfull"));
    }
}
