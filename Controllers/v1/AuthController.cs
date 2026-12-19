using System;
using System.Threading.Tasks;
using lovehub_backend.Common;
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


    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginRequest request)
    {
        var result = await _authService.loginAsync(request.email, request.password);

        return Ok(ApiResponse<object>.Ok(new
        {
            access_token = ""
        },


            "login successfull"));
    }

    [HttpPost("register")]
    public async Task<IActionResult> Register()
    {
        return Ok(new
        {
            Version = "v1",
            Data = new
            {
                register = "register"
            }
        });
    }

    [HttpPost("forgot-password")]
    public async Task<IActionResult> ForgotPassword()
    {
        return Ok(new
        {
            version = "v1",
            data = new
            {
                register = "forgot-password"
            }
        });
    }
}