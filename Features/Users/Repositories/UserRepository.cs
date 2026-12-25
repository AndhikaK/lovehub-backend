using System;
using System.Threading.Tasks;
using lovehub_backend.Features.Users.Dtos;
using lovehub_backend.Features.Users.Entities;
using lovehub_backend.Infrastructure.Persistence;
using Microsoft.AspNetCore.Mvc.ApplicationParts;
using Microsoft.EntityFrameworkCore;

public class UserRepository : IUserRepository
{
    private readonly AppDbContext _context;

    public UserRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<UserEntity> createNewUser(
        AccountProvider provider,
        string ProviderAccountId,
        string name,
        string password
    )
    {
        var user = new UserEntity { Name = name };

        user.Accounts.Add(
            new AccountEntity
            {
                Provider = provider,
                ProviderAccountId = ProviderAccountId,
                PasswordHash = password,
            }
        );

        await _context.Users.AddAsync(user);
        await _context.SaveChangesAsync();

        user.Accounts.Clear();

        return user;
    }

    public async Task<AccountEntity?> findAccountByProviderId(
        string providerId,
        AccountProvider provider
    )
    {
        var account = await _context.Accounts.FirstOrDefaultAsync(x =>
            x.ProviderAccountId == providerId && x.Provider == provider
        );

        return account;
    }

    public async Task<UserEntity?> findUserById(string userId)
    {
        var user = await _context.Users.FirstOrDefaultAsync(x => x.Id == Guid.Parse(userId));

        return user;
    }

    public async Task<UserEntity?> findUserByInvitationCode(string invitationCode)
    {
        var partner = await _context.Users.FirstOrDefaultAsync(x =>
            x.InvitationCode == invitationCode
        );

        if (partner is null)
            return null;

        var relationship = await _context.Relationships.FirstOrDefaultAsync(x =>
            x.PartnerId == partner.Id || x.UserId == partner.Id
        );

        if (relationship is not null)
            return null;

        return partner;
    }

    public async Task manageRelationship(bool isAdding, string userId, string partnerId)
    {
        if (isAdding)
        {
            RelationshipEntity relation = new RelationshipEntity
            {
                UserId = Guid.Parse(userId),
                PartnerId = Guid.Parse(partnerId),
                Type = RelationshipType.Casual,
            };
            _context.Relationships.Add(relation);

            await _context.SaveChangesAsync();
        }
        else { }
    }

    public async Task<UserEntity> updateUserById(
        string userId,
        UserEntity user,
        UpdateCurrentUserRequest request
    )
    {
        user.Name = request.name;

        await _context.SaveChangesAsync();

        return user;
    }
}
