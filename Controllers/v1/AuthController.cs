using System.Threading.Tasks;
using lovehub_backend.Common.Response;
using lovehub_backend.Features.Authencation;
using Microsoft.AspNetCore.Mvc;

namespace lovehub_backend.Controllers.v1;

[ApiController]
[Route("api/v1/auth")]
public class AuthController : ControllerBase
{
    public readonly IAuthService _authService;

    public AuthController(IAuthService authService)
    {
        _authService = authService;
    }

    protected IActionResult Respond<T>(ResponseDefinition definition, T? data = default)
    {
        var response = ApiResponse<T>.Create(definition, data);

        return StatusCode(definition.HttpStatusCode, response);
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginRequest request)
    {
        var result = await _authService.loginAsync(request.email, request.password);

        var accessToken = result.accessToken;

        return Respond(
            ApiResponseCodes.Success.Successful,
            new { accessToken = result.accessToken }
        );
    }

    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody] RegisterRequest request)
    {
        var result = await _authService.registerAsync(request, AccountProvider.Credential);

        return Respond(ApiResponseCodes.Success.Created, result);
    }

    [HttpPost("forgot-password")]
    public async Task<IActionResult> ForgotPassword()
    {
        return Ok(new { version = "v1", data = new { register = "forgot-password" } });
    }
}
