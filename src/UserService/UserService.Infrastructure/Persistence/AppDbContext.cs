using Microsoft.EntityFrameworkCore;
using UserService.Domain.Entities;

namespace UserService.Infrastructure.Persistence;

/// <summary>
/// EF Core database context for the UserService bounded context.
/// Maps the <c>user</c>, <c>user_favorite</c> and <c>currency</c> tables.
/// </summary>
public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    /// <summary>Application users.</summary>
    public DbSet<User> Users => Set<User>();

    /// <summary>User-favorite currency relationships.</summary>
    public DbSet<UserFavorite> UserFavorites => Set<UserFavorite>();

    /// <summary>Read-only access to currencies (owned by FinanceService).</summary>
    public DbSet<CurrencyReadModel> Currencies => Set<CurrencyReadModel>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<User>(entity =>
        {
            entity.ToTable("user");
            entity.HasKey(x => x.Id);
            entity.Property(x => x.Id).HasColumnName("id");
            entity.Property(x => x.Name).HasColumnName("name").HasMaxLength(100).IsRequired();
            entity.Property(x => x.PasswordHash).HasColumnName("password").HasMaxLength(200).IsRequired();
        });

        modelBuilder.Entity<UserFavorite>(entity =>
        {
            entity.ToTable("user_favorite");
            entity.HasKey(x => new { x.UserId, x.CurrencyId });
            entity.Property(x => x.UserId).HasColumnName("user_id");
            entity.Property(x => x.CurrencyId).HasColumnName("currency_id");
            entity.HasOne(x => x.User).WithMany(u => u.Favorites).HasForeignKey(x => x.UserId);
        });

        modelBuilder.Entity<CurrencyReadModel>(entity =>
        {
            entity.ToTable("currency");
            entity.HasKey(x => x.Id);
            entity.Property(x => x.Id).HasColumnName("id");
            entity.Property(x => x.Name).HasColumnName("name");
        });
    }
}
