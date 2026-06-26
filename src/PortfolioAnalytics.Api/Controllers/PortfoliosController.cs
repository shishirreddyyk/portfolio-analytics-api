using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PortfolioAnalytics.Api.Data;
using PortfolioAnalytics.Api.Dtos;
using PortfolioAnalytics.Api.Models;
using PortfolioAnalytics.Api.Services;

namespace PortfolioAnalytics.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PortfoliosController : ControllerBase
{
    private readonly AppDbContext _db;
    private readonly IAnalyticsService _analytics;

    public PortfoliosController(AppDbContext db, IAnalyticsService analytics)
    {
        _db = db;
        _analytics = analytics;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<PortfolioDto>>> GetAll()
        => Ok(await _db.Portfolios
            .Select(p => new PortfolioDto(p.Id, p.Name, p.ClientName, p.Positions.Count))
            .ToListAsync());

    [HttpGet("{id:int}")]
    public async Task<ActionResult<PortfolioDto>> Get(int id)
    {
        var p = await _db.Portfolios.Include(x => x.Positions)
                                    .FirstOrDefaultAsync(x => x.Id == id);
        if (p is null) return NotFound();
        return Ok(new PortfolioDto(p.Id, p.Name, p.ClientName, p.Positions.Count));
    }

    [HttpPost]
    public async Task<ActionResult<PortfolioDto>> Create(CreatePortfolioRequest req)
    {
        var p = new Portfolio { Name = req.Name, ClientName = req.ClientName };
        _db.Portfolios.Add(p);
        await _db.SaveChangesAsync();
        return CreatedAtAction(nameof(Get), new { id = p.Id },
            new PortfolioDto(p.Id, p.Name, p.ClientName, 0));
    }

    [HttpGet("{id:int}/analytics")]
    public async Task<ActionResult<PortfolioAnalyticsDto>> Analytics(int id)
    {
        var result = await _analytics.GetAnalyticsAsync(id);
        return result is null ? NotFound() : Ok(result);
    }
}
