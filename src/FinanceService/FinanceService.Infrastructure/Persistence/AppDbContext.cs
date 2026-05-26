using FinanceService.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace FinanceService.Infrastructure.Persistence;

/// <summary>
/// EF Core database context for the FinanceService bounded context.
/// Maps the <c>currency</c> and <c>user_favorite</c> tables.
/// </summary>
public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    /// <summary>Currencies with their current exchange rates.</summary>
    public DbSet<Currency> Currencies => Set<Currency>();

    /// <summary>User favorite currency mappings (cross-context read model).</summary>
    public DbSet<UserFavoriteReadModel> UserFavorites => Set<UserFavoriteReadModel>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Currency>(entity =>
        {
            entity.ToTable("currency");
            entity.HasKey(x => x.Id);
            entity.Property(x => x.Id).HasColumnName("id");
            entity.Property(x => x.Name).HasColumnName("name").HasMaxLength(50);
            entity.Property(x => x.Rate).HasColumnName("rate").HasColumnType("decimal(18,6)");
        });

        modelBuilder.Entity<UserFavoriteReadModel>(entity =>
        {
            entity.ToTable("user_favorite");
            entity.HasKey(x => new { x.UserId, x.CurrencyId });
            entity.Property(x => x.UserId).HasColumnName("user_id");
            entity.Property(x => x.CurrencyId).HasColumnName("currency_id");
        });
    }
}
