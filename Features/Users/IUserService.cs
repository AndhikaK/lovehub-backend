using System;
using System.Threading.Tasks;
using lovehub_backend.Features.Users.Dtos;
using lovehub_backend.Features.Users.Entities;

namespace lovehub_backend.Features.Users;

public interface IUserService
{
    Task<UserEntity> updateCurrentUser(string userId, UpdateCurrentUserRequest payload);

    Task<UserEntity> connectPartner(string userId, ConnectPartnerRequest payload);
}
