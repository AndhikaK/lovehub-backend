using System;
using System.Collections.Generic;

namespace lovehub_backend.Features.Users.Entities;

public class UserEntity
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public string Name { get; set; } = string.Empty;

    public string InvitationCode { get; set; } = string.Empty;

    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;

    public ICollection<AccountEntity> Accounts { get; set; } = new List<AccountEntity>();
}
