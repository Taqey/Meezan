using Meezan.Application.Common.Interfaces.Caching;
using Meezan.Application.Common.Interfaces.Persistence;
using Meezan.Application.Common.Interfaces.Queries.Settings;
using Meezan.Application.Common.Interfaces.Repositories.System;
using Meezan.Domain.Entities;
using Meezan.WebApi.Extensions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OutputCaching;

namespace Meezan.WebApi.Controllers.Admin;

[ApiController]
public class AdminSettingsController : ControllerBase
{
    private const string PublicCacheKey = "v1:settings:public";
    private readonly ISiteSettingsReadQuery _readQuery;
    private readonly ISiteSettingRepository _repo;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMarketCacheService _cache;

    public AdminSettingsController(
        ISiteSettingsReadQuery readQuery,
        ISiteSettingRepository repo,
        IUnitOfWork unitOfWork,
        IMarketCacheService cache)
    {
        _readQuery = readQuery;
        _repo = repo;
        _unitOfWork = unitOfWork;
        _cache = cache;
    }

    [HttpGet("api/settings/public")]
    [AllowAnonymous]
    [OutputCache(PolicyName = WebApiPerformanceExtensions.MarketRead300Policy)]
    [ProducesResponseType(typeof(Dictionary<string, string>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetPublic(CancellationToken ct)
        => Ok(await _readQuery.GetPublicSettingsAsync(ct));

    [HttpGet("api/admin/settings")]
    [Authorize(Roles = "Admin")]
    [ProducesResponseType(typeof(IReadOnlyList<SystemSettingDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll(CancellationToken ct)
        => Ok(await _readQuery.GetAllAsync(ct));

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

        var existing = await _repo.GetByKeyAsync(key, ct);
        if (existing is null)
        {
            existing = new SystemSetting
            {
                Key = key,
                Value = request.Value?.Trim() ?? string.Empty,
                Description = request.Description?.Trim(),
                UpdatedAt = DateTime.UtcNow
            };
            _repo.Add(existing);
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

        await _unitOfWork.SaveChangesAsync(ct);
        await _cache.RemoveAsync(PublicCacheKey, ct);
        return Ok(existing);
    }

    [HttpDelete("api/admin/settings/{key}")]
    [Authorize(Roles = "Admin")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(string key, CancellationToken ct)
    {
        var existing = await _repo.GetByKeyAsync(key, ct);
        if (existing is null) return NotFound();

        _repo.Remove(existing);
        await _unitOfWork.SaveChangesAsync(ct);
        await _cache.RemoveAsync(PublicCacheKey, ct);
        return NoContent();
    }
}
