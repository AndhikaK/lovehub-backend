using System;
using System.Threading.Tasks;
using lovehub_backend.Features.Games.Repositories;

namespace lovehub_backend.Features.Games;

public class GameService : IGameService
{
    private readonly IGameRepository _gameRepository;
    private readonly IUserRepository _userRepository;

    public GameService(IGameRepository gameRepository, IUserRepository userRepository)
    {
        _gameRepository = gameRepository;
        _userRepository = userRepository;
    }
}
