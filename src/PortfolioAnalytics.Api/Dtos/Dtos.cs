namespace PortfolioAnalytics.Api.Dtos;

public record PortfolioDto(int Id, string Name, string ClientName, int PositionCount);

public record CreatePortfolioRequest(string Name, string ClientName);

public record PositionDto(int Id, string Symbol, string AssetClass,
    decimal Quantity, decimal CostBasis, decimal CurrentPrice);

public record CreatePositionRequest(string Symbol, string AssetClass,
    decimal Quantity, decimal CostBasis, decimal CurrentPrice);

public record AllocationSliceDto(string AssetClass, decimal MarketValue, decimal Percent);

public record PortfolioAnalyticsDto(
    int PortfolioId,
    string Name,
    decimal MarketValue,
    decimal CostBasis,
    decimal UnrealizedPnL,
    decimal ReturnPct,
    IReadOnlyList<AllocationSliceDto> Allocation);
