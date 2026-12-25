using System;
using System.Threading.Tasks;
using lovehub_backend.Features.Users;
using lovehub_backend.Features.Users.Dtos;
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

    public async Task<UserEntity> connectPartner(string userId, ConnectPartnerRequest payload)
    {
        UserEntity? user = await _userRepository.findUserById(userId);

        if (user is null)
        {
            throw new InvalidOperationException($"User with ID '{userId}' was not found.");
        }

        UserEntity? partner = await _userRepository.findUserByInvitationCode(
            payload.InvitationCode
        );

        if (partner is null)
        {
            throw new InvalidOperationException(
                $"Invalid invitation Code or user is in relationship"
            );
        }

        await _userRepository.manageRelationship(
            isAdding: true,
            userId: user.Id.ToString(),
            partnerId: partner.Id.ToString()
        );

        return user;
    }
}
