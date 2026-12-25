using System.Threading.Tasks;
using lovehub_backend.Common.Extensions;
using lovehub_backend.Common.Response;
using lovehub_backend.Features.Users;
using lovehub_backend.Features.Users.Dtos;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace lovehub_backend.Controllers.v1;

[ApiController]
[Route("api/v1/users")]
public class UserController : ControllerBase
{
    public readonly IUserService _userService;

    public UserController(IUserService userService)
    {
        _userService = userService;
    }

    protected IActionResult Respond<T>(ResponseDefinition definition, T? data = default)
    {
        var response = ApiResponse<T>.Create(definition, data);

        return StatusCode(definition.HttpStatusCode, response);
    }

    [Authorize]
    [HttpGet("current-user")]
    public async Task<IActionResult> getCurrentUser()
    {
        var userId = User.GetUserId();
        return Respond(ApiResponseCodes.Success.Successful, new { userId = userId });
    }

    [Authorize]
    [HttpPut("current-user")]
    public async Task<IActionResult> updateCurrentUser([FromBody] UpdateCurrentUserRequest request)
    {
        var userId = User.GetUserId();

        var result = await _userService.updateCurrentUser(userId, request);

        return Respond(ApiResponseCodes.Success.Successful, result);
    }

    [Authorize]
    [HttpPost("connect-partner")]
    public async Task<IActionResult> connectPartner([FromBody] ConnectPartnerRequest request)
    {
        var userId = User.GetUserId();

        await _userService.connectPartner(userId, request);

        return Respond(ApiResponseCodes.Success.Successful, new { });
    }
}
