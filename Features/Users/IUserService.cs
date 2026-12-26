using System;
using System.Threading.Tasks;
using lovehub_backend.Features.Users.Dtos;
using lovehub_backend.Features.Users.Entities;

namespace lovehub_backend.Features.Users;

public interface IUserService
{
    Task<UserEntity> UpdateCurrentUser(string userId, UpdateCurrentUserRequest payload);

    Task<UserEntity> ConnectPartner(string userId, ConnectPartnerRequest payload);
}
