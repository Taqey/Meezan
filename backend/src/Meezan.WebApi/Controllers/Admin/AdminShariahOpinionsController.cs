using Meezan.Domain.Entities;
using Meezan.Domain.Enums;
using Meezan.Infrastructure.Persistence;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Meezan.WebApi.Controllers.Admin;

[ApiController]
[Route("api/admin/shariah")]
[Authorize(Roles = "Admin")]
public class AdminShariahOpinionsController : ControllerBase
{
    private readonly ApplicationDbContext _context;

    public AdminShariahOpinionsController(ApplicationDbContext context)
    {
        _context = context;
    }

    [HttpGet("{ticker}/opinions")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetOpinions(string ticker, CancellationToken ct)
    {
        var normalized = ticker.Trim().ToUpperInvariant();
        var stock = await _context.Stocks
            .AsNoTracking()
            .FirstOrDefaultAsync(s => s.Ticker == normalized, ct);

        if (stock is null)
        {
            return NotFound(new { error = $"Stock '{normalized}' not found." });
        }

        var opinions = await _context.ShariahSourceOpinions
            .AsNoTracking()
            .Where(o => o.StockId == stock.Id)
            .OrderBy(o => o.SourceKey)
            .Select(o => new
            {
                o.Id,
                SourceKey = o.SourceKey.ToString(),
                o.Status,
                o.Percentage,
                o.Note,
                o.SourceLastUpdated,
                o.FetchedAt
            })
            .ToListAsync(ct);

        return Ok(new { ticker = stock.Ticker, opinions });
    }

    public sealed record UpsertOpinionRequest(string SourceKey, string? Status, decimal? Percentage, string? Note);

    [HttpPut("{ticker}/opinions")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> UpsertOpinion(string ticker, [FromBody] UpsertOpinionRequest request, CancellationToken ct)
    {
        if (!Enum.TryParse<ShariahSourceKey>(request.SourceKey, true, out var sourceKey))
        {
            return BadRequest(new { error = "Invalid ShariahSourceKey." });
        }

        var normalized = ticker.Trim().ToUpperInvariant();
        var stock = await _context.Stocks
            .FirstOrDefaultAsync(s => s.Ticker == normalized, ct);

        if (stock is null)
        {
            return NotFound(new { error = $"Stock '{normalized}' not found." });
        }

        var opinion = await _context.ShariahSourceOpinions
            .FirstOrDefaultAsync(o => o.StockId == stock.Id && o.SourceKey == sourceKey, ct);

        var now = DateTime.UtcNow;
        if (opinion is null)
        {
            opinion = new ShariahSourceOpinion
            {
                StockId = stock.Id,
                SourceKey = sourceKey,
                Status = string.IsNullOrWhiteSpace(request.Status) ? null : request.Status.Trim(),
                Percentage = request.Percentage,
                Note = request.Note?.Trim(),
                SourceLastUpdated = now,
                FetchedAt = now
            };
            _context.ShariahSourceOpinions.Add(opinion);
        }
        else
        {
            opinion.Status = string.IsNullOrWhiteSpace(request.Status) ? null : request.Status.Trim();
            opinion.Percentage = request.Percentage;
            opinion.Note = request.Note?.Trim();
            opinion.SourceLastUpdated = now;
            opinion.FetchedAt = now;
        }

        await _context.SaveChangesAsync(ct);
        return Ok(new
        {
            opinion.Id,
            SourceKey = opinion.SourceKey.ToString(),
            opinion.Status,
            opinion.Percentage,
            opinion.Note,
            opinion.SourceLastUpdated
        });
    }
}
