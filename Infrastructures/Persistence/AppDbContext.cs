using lovehub_backend.Features.Games.Entities;
using lovehub_backend.Features.Users.Entities;
using Microsoft.EntityFrameworkCore;

namespace lovehub_backend.Infrastructure.Persistence;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options) { }

    public DbSet<UserEntity> Users => Set<UserEntity>();
    public DbSet<AccountEntity> Accounts => Set<AccountEntity>();
    public DbSet<RelationshipEntity> Relationships => Set<RelationshipEntity>();
    public DbSet<GuessMeQuestionsEntity> GuessMeQuestions => Set<GuessMeQuestionsEntity>();
    public DbSet<GuessMeAnswersEntity> GuessMeAnswers => Set<GuessMeAnswersEntity>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<UserEntity>(entity =>
        {
            entity.HasKey(x => x.Id);
            entity.Property(x => x.Name).HasMaxLength(100).IsRequired();
            entity.Property(x => x.InvitationCode).HasMaxLength(8).IsRequired(false);
            entity.HasIndex(x => x.InvitationCode).IsUnique();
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

        modelBuilder.Entity<RelationshipEntity>(entity =>
        {
            entity.ToTable("relationships");

            entity.HasKey(r => r.Id);

            entity
                .HasOne(r => r.User)
                .WithMany()
                .HasForeignKey(r => r.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            entity
                .HasOne(r => r.Partner)
                .WithMany()
                .HasForeignKey(r => r.PartnerId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.Property(r => r.Type).HasConversion<string>().HasMaxLength(30);
        });

        modelBuilder.Entity<GuessMeQuestionsEntity>(entity =>
        {
            entity.HasKey(x => x.Id);
            entity.Property(x => x.Question).HasColumnType("text").IsRequired();
            entity
                .HasMany(x => x.Answers)
                .WithOne(x => x.Question)
                .HasForeignKey(x => x.QuestionId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<GuessMeAnswersEntity>(entity =>
        {
            entity.HasKey(x => x.Id);
            entity.Property(x => x.Answer).HasColumnType("text").IsRequired();
            entity.HasIndex(x => x.QuestionId);
        });
    }
}
