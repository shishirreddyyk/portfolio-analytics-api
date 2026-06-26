using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using PortfolioAnalytics.Api.Data;
using PortfolioAnalytics.Api.Models;
using PortfolioAnalytics.Api.Services;
using Xunit;

namespace PortfolioAnalytics.Tests;

public class AnalyticsServiceTests
{
    // Real SQLite (in-memory) so EF Core actually issues SQL, not a fake store.
    private static AppDbContext NewDb(out SqliteConnection conn)
    {
        conn = new SqliteConnection("DataSource=:memory:");
        conn.Open();
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseSqlite(conn)
            .Options;
        var db = new AppDbContext(options);
        db.Database.EnsureCreated();
        return db;
    }

    private static Portfolio Sample() => new()
    {
        Name = "Test",
        ClientName = "Client",
        Positions = new List<Position>
        {
            new() { Symbol = "AAA", AssetClass = AssetClass.Equity,      Quantity = 10, CostBasis = 1000m, CurrentPrice = 150m }, // MV 1500
            new() { Symbol = "BBB", AssetClass = AssetClass.FixedIncome, Quantity = 5,  CostBasis = 500m,  CurrentPrice = 80m  }  // MV  400
        }
    };

    [Fact]
    public async Task Computes_market_value_cost_and_pnl()
    {
        using var db = NewDb(out var conn);
        db.Portfolios.Add(Sample());
        await db.SaveChangesAsync();

        var result = await new AnalyticsService(db).GetAnalyticsAsync(1);

        Assert.NotNull(result);
        Assert.Equal(1900m, result!.MarketValue);
        Assert.Equal(1500m, result.CostBasis);
        Assert.Equal(400m, result.UnrealizedPnL);
        conn.Dispose();
    }

    [Fact]
    public async Task Computes_return_percent_rounded()
    {
        using var db = NewDb(out var conn);
        db.Portfolios.Add(Sample());
        await db.SaveChangesAsync();

        var result = await new AnalyticsService(db).GetAnalyticsAsync(1);

        Assert.Equal(26.67m, result!.ReturnPct); // 400 / 1500 * 100
        conn.Dispose();
    }

    [Fact]
    public async Task Allocation_breaks_down_by_asset_class_and_sums_to_100()
    {
        using var db = NewDb(out var conn);
        db.Portfolios.Add(Sample());
        await db.SaveChangesAsync();

        var result = await new AnalyticsService(db).GetAnalyticsAsync(1);

        Assert.Equal(2, result!.Allocation.Count);
        Assert.InRange(result.Allocation.Sum(a => a.Percent), 99.9m, 100.1m);
        Assert.Equal("Equity", result.Allocation[0].AssetClass); // largest slice first
        conn.Dispose();
    }

    [Fact]
    public async Task Returns_null_for_unknown_portfolio()
    {
        using var db = NewDb(out var conn);
        var result = await new AnalyticsService(db).GetAnalyticsAsync(999);
        Assert.Null(result);
        conn.Dispose();
    }
}
