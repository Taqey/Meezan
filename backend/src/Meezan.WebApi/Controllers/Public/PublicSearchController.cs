using Meezan.Infrastructure.Persistence;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Meezan.WebApi.Controllers.Public;

[ApiController]
[Route("api/public/search")]
public class PublicSearchController : ControllerBase
{
    private readonly ApplicationDbContext _db;

    public PublicSearchController(ApplicationDbContext db)
    {
        _db = db;
    }

    [HttpGet]
    public async Task<IActionResult> Search([FromQuery] string? q, CancellationToken ct)
    {
        var term = q?.Trim();
        if (string.IsNullOrWhiteSpace(term))
        {
            return Ok(new { funds = Array.Empty<object>(), stocks = Array.Empty<object>(), indices = Array.Empty<object>() });
        }

        var funds = await _db.Funds
            .AsNoTracking()
            .Where(f => f.IsActive &&
                        ((f.NameAr != null && f.NameAr.Contains(term)) ||
                         (f.NameEn != null && f.NameEn.Contains(term)) ||
                         (f.Code != null && f.Code.Contains(term))))
            .OrderByDescending(f => f.Return1Y)
            .Take(5)
            .Select(f => new { f.Id, f.Slug, f.NameAr, f.NameEn, f.Return1Y, f.IsIslamic })
            .ToListAsync(ct);

        var stocks = await _db.Stocks
            .AsNoTracking()
            .Where(s => s.IsActive &&
                        (s.Ticker.Contains(term) ||
                         (s.NameAr != null && s.NameAr.Contains(term)) ||
                         (s.NameEn != null && s.NameEn.Contains(term))))
            .Take(5)
            .Select(s => new { s.Id, s.Ticker, s.NameAr, s.NameEn })
            .ToListAsync(ct);

        var indices = await _db.Indices
            .AsNoTracking()
            .Where(i => i.Code.Contains(term) ||
                        (i.NameAr != null && i.NameAr.Contains(term)) ||
                        (i.NameEn != null && i.NameEn.Contains(term)))
            .Take(3)
            .Select(i => new { i.Id, i.Code, i.NameAr, i.NameEn })
            .ToListAsync(ct);

        return Ok(new { funds, stocks, indices });
    }
}
