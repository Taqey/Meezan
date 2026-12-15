using Meezan.Domain.Entities;
using Meezan.Infrastructure.Persistence;
using Meezan.WebApi.Extensions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OutputCaching;
using Microsoft.EntityFrameworkCore;

namespace Meezan.WebApi.Controllers.Admin;

[ApiController]
public class AdminSettingsController : ControllerBase
{
    private static readonly Dictionary<string, string> PublicDefaults = new(StringComparer.OrdinalIgnoreCase)
    {
        ["ASSISTANT_INFLATION_RATE"] = "14.5",
        ["ASSISTANT_DEBT_REF_RATE"] = "20.0",
        ["ASSISTANT_DEBT_MARGIN"] = "3.0",
        ["ASSISTANT_DTI_GREEN"] = "36",
        ["ASSISTANT_DTI_YELLOW"] = "43",
        ["ASSISTANT_DTI_ORANGE"] = "50",
        ["ASSISTANT_RET_FI"] = "21.0",
        ["ASSISTANT_RET_INDEX"] = "30.0",
        ["ASSISTANT_RET_GOLD"] = "15.0",
        ["PUBLIC_RISK_FREE_RATE_NET"] = "20.0",
        ["PUBLIC_RISK_FREE_RATE_GROSS"] = "25.0"
    };

    private readonly ApplicationDbContext _context;

    public AdminSettingsController(ApplicationDbContext context)
    {
        _context = context;
    }

    [HttpGet("api/settings/public")]
    [AllowAnonymous]
    [OutputCache(PolicyName = WebApiPerformanceExtensions.MarketRead300Policy)]
    [ProducesResponseType(typeof(Dictionary<string, string>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetPublic(CancellationToken ct)
    {
        var result = new Dictionary<string, string>(PublicDefaults, StringComparer.OrdinalIgnoreCase);
        var dbSettings = await _context.SystemSettings
            .AsNoTracking()
            .Where(s => s.Key.StartsWith("ASSISTANT_")
                     || s.Key.StartsWith("PUBLIC_")
                     || s.Key == "USD_EGP_RATE"
                     || s.Key == "التضخم")
            .ToListAsync(ct);

        foreach (var s in dbSettings)
        {
            result[s.Key] = s.Value;
        }

        if (result.TryGetValue("التضخم", out var arabicInflation) &&
            !string.IsNullOrWhiteSpace(arabicInflation) &&
            !dbSettings.Any(s => string.Equals(s.Key, "ASSISTANT_INFLATION_RATE", StringComparison.OrdinalIgnoreCase)))
        {
            result["ASSISTANT_INFLATION_RATE"] = arabicInflation;
        }

        return Ok(result);
    }

    [HttpGet("api/admin/settings")]
    [Authorize(Roles = "Admin")]
    [ProducesResponseType(typeof(List<SystemSetting>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll(CancellationToken ct)
    {
        var items = await _context.SystemSettings
            .AsNoTracking()
            .OrderBy(s => s.Key)
            .ToListAsync(ct);
        return Ok(items);
    }

    public sealed record UpsertSettingRequest(string Key, string Value, string? Description);

    [HttpPut("api/admin/settings")]
    [Authorize(Roles = "Admin")]
    [ProducesResponseType(typeof(SystemSetting), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Upsert([FromBody] UpsertSettingRequest request, CancellationToken ct)
    {
        var key = request.Key?.Trim();
        if (string.IsNullOrWhiteSpace(key))
        {
            return BadRequest(new { error = "Setting key is required." });
        }

        var existing = await _context.SystemSettings
            .FirstOrDefaultAsync(s => s.Key == key, ct);

        if (existing is null)
        {
            existing = new SystemSetting
            {
                Key = key,
                Value = request.Value?.Trim() ?? string.Empty,
                Description = request.Description?.Trim(),
                UpdatedAt = DateTime.UtcNow
            };
            _context.SystemSettings.Add(existing);
        }
        else
        {
            existing.Value = request.Value?.Trim() ?? string.Empty;
            if (request.Description is not null)
            {
                existing.Description = request.Description.Trim();
            }
            existing.UpdatedAt = DateTime.UtcNow;
        }

        await _context.SaveChangesAsync(ct);
        return Ok(existing);
    }

    [HttpDelete("api/admin/settings/{key}")]
    [Authorize(Roles = "Admin")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(string key, CancellationToken ct)
    {
        var existing = await _context.SystemSettings
            .FirstOrDefaultAsync(s => s.Key == key, ct);
        if (existing is null)
        {
            return NotFound();
        }

        _context.SystemSettings.Remove(existing);
        await _context.SaveChangesAsync(ct);
        return NoContent();
    }
}
