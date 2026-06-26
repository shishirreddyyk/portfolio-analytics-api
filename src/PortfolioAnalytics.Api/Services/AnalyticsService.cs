using Microsoft.EntityFrameworkCore;
using PortfolioAnalytics.Api.Data;
using PortfolioAnalytics.Api.Dtos;

namespace PortfolioAnalytics.Api.Services;

public interface IAnalyticsService
{
    Task<PortfolioAnalyticsDto?> GetAnalyticsAsync(int portfolioId);
}

public class AnalyticsService : IAnalyticsService
{
    private readonly AppDbContext _db;
    public AnalyticsService(AppDbContext db) => _db = db;

    public async Task<PortfolioAnalyticsDto?> GetAnalyticsAsync(int portfolioId)
    {
        var portfolio = await _db.Portfolios
            .Include(p => p.Positions)
            .FirstOrDefaultAsync(p => p.Id == portfolioId);

        if (portfolio is null) return null;

        var positions = portfolio.Positions;
        decimal marketValue = positions.Sum(p => p.Quantity * p.CurrentPrice);
        decimal costBasis   = positions.Sum(p => p.CostBasis);
        decimal unrealized  = marketValue - costBasis;
        decimal returnPct   = costBasis == 0 ? 0 : Math.Round(unrealized / costBasis * 100m, 2);

        var allocation = positions
            .GroupBy(p => p.AssetClass)
            .Select(g =>
            {
                decimal mv = g.Sum(p => p.Quantity * p.CurrentPrice);
                decimal pct = marketValue == 0 ? 0 : Math.Round(mv / marketValue * 100m, 2);
                return new AllocationSliceDto(g.Key.ToString(), Math.Round(mv, 2), pct);
            })
            .OrderByDescending(a => a.MarketValue)
            .ToList();

        return new PortfolioAnalyticsDto(
            portfolio.Id,
            portfolio.Name,
            Math.Round(marketValue, 2),
            Math.Round(costBasis, 2),
            Math.Round(unrealized, 2),
            returnPct,
            allocation);
    }
}
