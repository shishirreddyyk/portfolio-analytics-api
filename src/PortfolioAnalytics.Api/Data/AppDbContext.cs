using Microsoft.EntityFrameworkCore;
using PortfolioAnalytics.Api.Models;

namespace PortfolioAnalytics.Api.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Portfolio> Portfolios => Set<Portfolio>();
    public DbSet<Position> Positions => Set<Position>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Portfolio>(e =>
        {
            e.Property(p => p.Name).IsRequired().HasMaxLength(200);
            e.Property(p => p.ClientName).HasMaxLength(200);
            e.HasMany(p => p.Positions)
             .WithOne(pos => pos.Portfolio!)
             .HasForeignKey(pos => pos.PortfolioId)
             .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<Position>(e =>
        {
            e.Property(p => p.Symbol).IsRequired().HasMaxLength(20);
            e.Property(p => p.Quantity).HasColumnType("decimal(18,4)");
            e.Property(p => p.CostBasis).HasColumnType("decimal(18,2)");
            e.Property(p => p.CurrentPrice).HasColumnType("decimal(18,4)");
        });
    }
}
