using System;

namespace lovehub_backend.Features.Users.Entities;

public class AccountEntity
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public Guid UserId { get; set; }

    public string Provider { get; set; } = string.Empty;

    public string ProviderAccountId { get; set; } = string.Empty;

    public string? PasswordHash { get; set; }

    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;

    // Navigation property
    public UserEntity User { get; set; } = null!;
}
