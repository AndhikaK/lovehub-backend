using System.Threading.Tasks;
using lovehub_backend.Common.Extensions;
using lovehub_backend.Common.Response;
using lovehub_backend.Features.Games;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace lovehub_backend.Controllers.v1;

[ApiController]
[Route("api/v1/games")]
class GameController : ControllerBase
{
    public readonly IGameService _gameService;

    public GameController(IGameService gameService)
    {
        _gameService = gameService;
    }

    protected IActionResult Respond<T>(ResponseDefinition definition, T? data = default)
    {
        var response = ApiResponse<T>.Create(definition, data);

        return StatusCode(definition.HttpStatusCode, response);
    }

    public async Task<IActionResult> startGame()
    {
        // TODO select game

        // TODO

        // TODO

        return Ok();
    }
}
