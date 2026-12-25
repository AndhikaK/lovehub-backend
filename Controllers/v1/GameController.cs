using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;

namespace lovehub_backend.Controllers.v1;

[ApiController]
[Route("api/v1/games")]
class GameController : ControllerBase
{
    public async Task<IActionResult> startGame()
    {
        // TODO select game

        // TODO

        // TODO

        return Ok();
    }
}
