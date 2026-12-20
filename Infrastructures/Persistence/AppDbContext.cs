using lovehub_backend.Features.Users.Entities;
using Microsoft.EntityFrameworkCore;

namespace lovehub_backend.Infrastructure.Persistence;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options) { }

    public DbSet<UserEntity> Users => Set<UserEntity>();
    public DbSet<AccountEntity> Accounts => Set<AccountEntity>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<UserEntity>(entity =>
        {
            entity.HasKey(x => x.Id);

            entity.Property(x => x.Name).HasMaxLength(100).IsRequired();

            entity
                .HasMany(x => x.Accounts)
                .WithOne(x => x.User)
                .HasForeignKey(x => x.UserId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<AccountEntity>(entity =>
        {
            entity.HasKey(x => x.Id);

            entity.HasIndex(x => new { x.Provider, x.ProviderAccountId }).IsUnique();

            entity.Property(x => x.Provider).HasMaxLength(50).IsRequired();

            entity.Property(x => x.Provider).HasConversion<string>().HasMaxLength(50);

            entity.Property(x => x.ProviderAccountId).HasMaxLength(255).IsRequired();
        });
    }
}
