using System;
using System.Threading.Tasks;
using lovehub_backend.Features.Users.Dtos;
using lovehub_backend.Features.Users.Entities;

public interface IUserRepository
{
    Task<AccountEntity?> findAccountByProviderId(string providerId, AccountProvider provider);

    Task<UserEntity> createNewUser(
        AccountProvider provider,
        string ProviderAccountId,
        string name,
        string password
    );

    Task<UserEntity?> findUserById(string userId);

    Task<UserEntity> updateUserById(
        string userId,
        UserEntity user,
        UpdateCurrentUserRequest request
    );

    Task<UserEntity?> findUserByInvitationCode(string invitationCode);

    Task manageRelationship(bool isAdding, string userId, string partnerId);
}
