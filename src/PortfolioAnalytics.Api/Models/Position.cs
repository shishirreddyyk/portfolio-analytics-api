namespace PortfolioAnalytics.Api.Models;

public class Position
{
    public int Id { get; set; }
    public int PortfolioId { get; set; }
    public Portfolio? Portfolio { get; set; }

    public string Symbol { get; set; } = string.Empty;
    public AssetClass AssetClass { get; set; }
    public decimal Quantity { get; set; }
    public decimal CostBasis { get; set; }
    public decimal CurrentPrice { get; set; }
}
