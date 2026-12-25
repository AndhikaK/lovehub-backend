using System;
using System.Threading.Tasks;
using lovehub_backend.Features.Users;
using lovehub_backend.Features.Users.Entities;

public class UserService : IUserService
{
    private readonly IUserRepository _userRepository;

    public UserService(IUserRepository userRepository)
    {
        _userRepository = userRepository;
    }

    public async Task<UserEntity> updateCurrentUser(string userId, UpdateCurrentUserRequest payload)
    {
        UserEntity? user = await _userRepository.findUserById(userId);

        if (user is null)
        {
            throw new InvalidOperationException($"User with ID '{userId}' was not found.");
        }

        await _userRepository.updateUserById(userId, user, payload);

        return user;
    }
}
