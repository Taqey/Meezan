using System.Security.Claims;
using Meezan.Domain.Entities;
using Meezan.Infrastructure.Persistence;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Meezan.WebApi.Controllers.Public;

[ApiController]
[Route("api/me")]
[Authorize]
public class MeController : ControllerBase
{
    private readonly ApplicationDbContext _db;

    public MeController(ApplicationDbContext db)
    {
        _db = db;
    }

    private string? GetUserId() =>
        User.FindFirstValue(ClaimTypes.NameIdentifier) ?? User.FindFirstValue("sub");

    public sealed record SaveProfileRequest(string? ProfileJson, string? FavoritesJson, string? CompletedLessonsJson);
    public sealed record HoldingRequest(string Bucket, string AssetName, decimal CurrentValueEgp, string? Notes);

    [HttpGet("profile")]
    public async Task<IActionResult> GetProfile(CancellationToken ct)
    {
        var userId = GetUserId();
        if (string.IsNullOrWhiteSpace(userId)) return Unauthorized();

        var profile = await _db.UserFinancialProfiles
            .AsNoTracking()
            .FirstOrDefaultAsync(p => p.UserId == userId, ct);

        if (profile is null)
        {
            return Ok(new
            {
                hasProfile = false,
                profileJson = "{}",
                favoritesJson = "[]",
                completedLessonsJson = "[]",
                updatedAtUtc = (DateTime?)null
            });
        }

        return Ok(new
        {
            hasProfile = true,
            profile.ProfileJson,
            profile.FavoritesJson,
            profile.CompletedLessonsJson,
            profile.UpdatedAtUtc
        });
    }

    [HttpPut("profile")]
    public async Task<IActionResult> SaveProfile([FromBody] SaveProfileRequest req, CancellationToken ct)
    {
        var userId = GetUserId();
        if (string.IsNullOrWhiteSpace(userId)) return Unauthorized();

        var profile = await _db.UserFinancialProfiles
            .FirstOrDefaultAsync(p => p.UserId == userId, ct);

        if (profile is null)
        {
            profile = new UserFinancialProfile
            {
                UserId = userId,
                ProfileJson = req.ProfileJson ?? "{}",
                FavoritesJson = req.FavoritesJson ?? "[]",
                CompletedLessonsJson = req.CompletedLessonsJson ?? "[]",
                UpdatedAtUtc = DateTime.UtcNow
            };
            _db.UserFinancialProfiles.Add(profile);
        }
        else
        {
            if (req.ProfileJson is not null) profile.ProfileJson = req.ProfileJson;
            if (req.FavoritesJson is not null) profile.FavoritesJson = req.FavoritesJson;
            if (req.CompletedLessonsJson is not null) profile.CompletedLessonsJson = req.CompletedLessonsJson;
            profile.UpdatedAtUtc = DateTime.UtcNow;
        }

        await _db.SaveChangesAsync(ct);
        return Ok(new
        {
            hasProfile = true,
            profile.ProfileJson,
            profile.FavoritesJson,
            profile.CompletedLessonsJson,
            profile.UpdatedAtUtc
        });
    }

    [HttpGet("holdings")]
    public async Task<IActionResult> GetHoldings(CancellationToken ct)
    {
        var userId = GetUserId();
        if (string.IsNullOrWhiteSpace(userId)) return Unauthorized();

        var items = await _db.UserPortfolioHoldings
            .AsNoTracking()
            .Where(h => h.UserId == userId)
            .OrderByDescending(h => h.CurrentValueEgp)
            .ToListAsync(ct);

        return Ok(items);
    }

    [HttpPost("holdings")]
    public async Task<IActionResult> CreateHolding([FromBody] HoldingRequest req, CancellationToken ct)
    {
        var userId = GetUserId();
        if (string.IsNullOrWhiteSpace(userId)) return Unauthorized();
        if (string.IsNullOrWhiteSpace(req.AssetName) || req.CurrentValueEgp < 0)
            return BadRequest(new { message = "بيانات الأصل غير صالحة." });

        var item = new UserPortfolioHolding
        {
            UserId = userId,
            Bucket = string.IsNullOrWhiteSpace(req.Bucket) ? "core" : req.Bucket.Trim().ToLowerInvariant(),
            AssetName = req.AssetName.Trim(),
            CurrentValueEgp = req.CurrentValueEgp,
            Notes = req.Notes?.Trim(),
            UpdatedAtUtc = DateTime.UtcNow
        };

        _db.UserPortfolioHoldings.Add(item);
        await _db.SaveChangesAsync(ct);
        return Ok(item);
    }

    [HttpPut("holdings/{id:int}")]
    public async Task<IActionResult> UpdateHolding(int id, [FromBody] HoldingRequest req, CancellationToken ct)
    {
        var userId = GetUserId();
        if (string.IsNullOrWhiteSpace(userId)) return Unauthorized();

        // Ownership check prevents IDOR across users.
        var item = await _db.UserPortfolioHoldings.FirstOrDefaultAsync(h => h.Id == id && h.UserId == userId, ct);
        if (item is null) return NotFound();
        if (string.IsNullOrWhiteSpace(req.AssetName) || req.CurrentValueEgp < 0)
            return BadRequest(new { message = "بيانات الأصل غير صالحة." });

        item.Bucket = string.IsNullOrWhiteSpace(req.Bucket) ? item.Bucket : req.Bucket.Trim().ToLowerInvariant();
        item.AssetName = req.AssetName.Trim();
        item.CurrentValueEgp = req.CurrentValueEgp;
        item.Notes = req.Notes?.Trim();
        item.UpdatedAtUtc = DateTime.UtcNow;

        await _db.SaveChangesAsync(ct);
        return Ok(item);
    }

    [HttpDelete("holdings/{id:int}")]
    public async Task<IActionResult> DeleteHolding(int id, CancellationToken ct)
    {
        var userId = GetUserId();
        if (string.IsNullOrWhiteSpace(userId)) return Unauthorized();

        var item = await _db.UserPortfolioHoldings.FirstOrDefaultAsync(h => h.Id == id && h.UserId == userId, ct);
        if (item is null) return NotFound();

        _db.UserPortfolioHoldings.Remove(item);
        await _db.SaveChangesAsync(ct);
        return NoContent();
    }
}
