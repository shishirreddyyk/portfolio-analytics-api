# Portfolio Analytics API

A small but real ASP.NET Core 8 Web API for tracking investment portfolios and
computing analytics on them - market value, unrealized P/L, return %, and
allocation by asset class. Built to be the kind of data-heavy backend an
investment-analytics product runs on.

Built with **C#, ASP.NET Core 8, Entity Framework Core 8, and SQL (SQLite locally,
SQL Server with a one-line provider swap).**

## What it does

- Model portfolios and their positions (symbol, asset class, quantity, cost basis, price)
- Persist them through EF Core with a real relational schema and migrations
- Compute portfolio analytics in a service layer: market value, cost basis,
  unrealized P/L, return %, and percentage allocation by asset class
- Expose everything as a REST API documented with Swagger

## Run it (about 5 minutes)

You need the .NET 8 SDK (`dotnet --version` should print 8.x).

```bash
# 1. install the EF CLI once (if you don't have it)
dotnet tool install --global dotnet-ef

# 2. create the solution and wire up the projects
dotnet new sln -n PortfolioAnalytics
dotnet sln add src/PortfolioAnalytics.Api/PortfolioAnalytics.Api.csproj
dotnet sln add tests/PortfolioAnalytics.Tests/PortfolioAnalytics.Tests.csproj

# 3. create the initial EF Core migration (this is the real EF schema)
dotnet ef migrations add InitialCreate \
  --project src/PortfolioAnalytics.Api \
  --startup-project src/PortfolioAnalytics.Api

# 4. run the API (applies the migration + seeds a sample portfolio on startup)
dotnet run --project src/PortfolioAnalytics.Api
```

Then open the Swagger UI at the URL it prints (e.g. http://localhost:5xxx/swagger)
and call:

- `GET /api/portfolios` - list portfolios
- `GET /api/portfolios/1/analytics` - market value, P/L, return %, allocation
- `POST /api/portfolios` and `POST /api/portfolios/1/positions` - add your own

## Measure answer quality (run the tests)

```bash
dotnet test
```

This runs the xUnit suite against a real SQLite database and checks the analytics
math (market value, P/L, return %, allocation). Paste the `Passed!` line back to
update the resume metric with the real test count.

## Swap to SQL Server (gets you the SQL Server keyword - honestly)

The data layer is provider-agnostic. To run on SQL Server:

1. Add the provider: `dotnet add src/PortfolioAnalytics.Api package Microsoft.EntityFrameworkCore.SqlServer`
2. In `Program.cs`, change `options.UseSqlite(...)` to `options.UseSqlServer(...)`
   and point the connection string at your SQL Server instance.
3. Re-run the migration and start the app. No other code changes.

Once you have actually run it on SQL Server, "SQL Server" is a real, defensible line.

## Project layout

```
portfolio-analytics-api/
  src/PortfolioAnalytics.Api/
    Program.cs              # DI, DbContext registration, Swagger, migrate + seed
    Models/                 # Portfolio, Position, AssetClass
    Data/                   # AppDbContext (EF Core), DbSeeder
    Dtos/                   # request/response records
    Services/               # AnalyticsService - the portfolio math
    Controllers/            # Portfolios + Positions REST endpoints
  tests/PortfolioAnalytics.Tests/
    AnalyticsServiceTests.cs # xUnit, real SQLite, checks the analytics
  Dockerfile                 # multi-stage build -> runnable container image
```

## Resume bullets (fill the test count in after you run `dotnet test`)

- **Portfolio Analytics API - ASP.NET Core 8, Entity Framework Core, SQL**
  * Built a REST API for investment portfolios and positions (C#, ASP.NET Core 8,
    EF Core 8) with a relational schema, migrations, and a service layer that
    computes market value, unrealized P/L, return %, and allocation by asset class
  * Modeled the domain with EF Core (one-to-many portfolios/positions, decimal
    precision, cascade delete) and kept the data layer provider-agnostic -
    SQLite locally, SQL Server with a one-line swap
  * Wrote __ xUnit tests against a real SQLite database covering the analytics
    math; documented the API with Swagger and containerized it with Docker
