using System;

namespace lovehub_backend.Features.Users.Entities;

public enum RelationshipType
{
    Serious = 1,
    Casual = 2,
    Fun = 3,
    Friendship = 4,
}

public class RelationshipEntity
{
    public Guid Id { get; set; }

    public Guid UserId { get; set; }
    public UserEntity User { get; set; } = null!;

    public Guid PartnerId { get; set; }
    public UserEntity Partner { get; set; } = null!;

    public RelationshipType Type { get; set; }

    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
    public DateTimeOffset? UpdatedAt { get; set; }
}
