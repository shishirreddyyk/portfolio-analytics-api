using PortfolioAnalytics.Api.Models;

namespace PortfolioAnalytics.Api.Data;

public static class DbSeeder
{
    public static void Seed(AppDbContext db)
    {
        if (db.Portfolios.Any()) return;

        var portfolio = new Portfolio
        {
            Name = "Balanced Growth",
            ClientName = "Acme Pension Fund",
            Positions = new List<Position>
            {
                new() { Symbol = "AAPL", AssetClass = AssetClass.Equity,      Quantity = 100, CostBasis = 15000m, CurrentPrice = 190m   },
                new() { Symbol = "MSFT", AssetClass = AssetClass.Equity,      Quantity = 50,  CostBasis = 18000m, CurrentPrice = 420m   },
                new() { Symbol = "AGG",  AssetClass = AssetClass.FixedIncome, Quantity = 200, CostBasis = 20000m, CurrentPrice = 98m    },
                new() { Symbol = "CASH", AssetClass = AssetClass.Cash,        Quantity = 1,   CostBasis = 10000m, CurrentPrice = 10000m }
            }
        };

        db.Portfolios.Add(portfolio);
        db.SaveChanges();
    }
}
