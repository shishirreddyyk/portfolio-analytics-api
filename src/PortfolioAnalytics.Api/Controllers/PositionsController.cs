using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PortfolioAnalytics.Api.Data;
using PortfolioAnalytics.Api.Dtos;
using PortfolioAnalytics.Api.Models;

namespace PortfolioAnalytics.Api.Controllers;

[ApiController]
[Route("api/portfolios/{portfolioId:int}/positions")]
public class PositionsController : ControllerBase
{
    private readonly AppDbContext _db;
    public PositionsController(AppDbContext db) => _db = db;

    [HttpGet]
    public async Task<ActionResult<IEnumerable<PositionDto>>> GetAll(int portfolioId)
    {
        if (!await _db.Portfolios.AnyAsync(p => p.Id == portfolioId)) return NotFound();

        var positions = await _db.Positions
            .Where(p => p.PortfolioId == portfolioId)
            .Select(p => new PositionDto(p.Id, p.Symbol, p.AssetClass.ToString(),
                p.Quantity, p.CostBasis, p.CurrentPrice))
            .ToListAsync();

        return Ok(positions);
    }

    [HttpPost]
    public async Task<ActionResult<PositionDto>> Create(int portfolioId, CreatePositionRequest req)
    {
        if (!await _db.Portfolios.AnyAsync(p => p.Id == portfolioId)) return NotFound();

        if (!Enum.TryParse<AssetClass>(req.AssetClass, ignoreCase: true, out var assetClass))
            return BadRequest($"Invalid asset class: {req.AssetClass}");

        var pos = new Position
        {
            PortfolioId  = portfolioId,
            Symbol       = req.Symbol,
            AssetClass   = assetClass,
            Quantity     = req.Quantity,
            CostBasis    = req.CostBasis,
            CurrentPrice = req.CurrentPrice
        };

        _db.Positions.Add(pos);
        await _db.SaveChangesAsync();

        return CreatedAtAction(nameof(GetAll), new { portfolioId },
            new PositionDto(pos.Id, pos.Symbol, pos.AssetClass.ToString(),
                pos.Quantity, pos.CostBasis, pos.CurrentPrice));
    }
}
