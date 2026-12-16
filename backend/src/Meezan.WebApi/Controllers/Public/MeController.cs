using System.Security.Claims;
using Meezan.Application.Common.Interfaces.Persistence;
using Meezan.Application.Common.Interfaces.Queries.Profile;
using Meezan.Application.Common.Interfaces.Repositories.Profile;
using Meezan.Domain.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Meezan.WebApi.Controllers.Public;

[ApiController]
[Route("api/me")]
[Authorize]
public class MeController : ControllerBase
{
    private readonly IUserProfileReadQuery _readQuery;
    private readonly IUserProfileRepository _repo;
    private readonly IUnitOfWork _unitOfWork;

    public MeController(IUserProfileReadQuery readQuery, IUserProfileRepository repo, IUnitOfWork unitOfWork)
    {
        _readQuery = readQuery;
        _repo = repo;
        _unitOfWork = unitOfWork;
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
        return Ok(await _readQuery.GetProfileAsync(userId, ct));
    }

    [HttpPut("profile")]
    public async Task<IActionResult> SaveProfile([FromBody] SaveProfileRequest req, CancellationToken ct)
    {
        var userId = GetUserId();
        if (string.IsNullOrWhiteSpace(userId)) return Unauthorized();

        var profile = await _repo.GetProfileByUserIdAsync(userId, ct);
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
            _repo.AddProfile(profile);
        }
        else
        {
            profile.UpdateSections(req.ProfileJson, req.FavoritesJson, req.CompletedLessonsJson);
        }

        await _unitOfWork.SaveChangesAsync(ct);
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
        return Ok(await _readQuery.GetHoldingsAsync(userId, ct));
    }

    [HttpPost("holdings")]
    public async Task<IActionResult> CreateHolding([FromBody] HoldingRequest req, CancellationToken ct)
    {
        var userId = GetUserId();
        if (string.IsNullOrWhiteSpace(userId)) return Unauthorized();
        if (string.IsNullOrWhiteSpace(req.AssetName) || req.CurrentValueEgp < 0)
            return BadRequest(new { message = "بيانات الأصل غير صالحة." });

        var item = new UserPortfolioHolding { UserId = userId };
        item.UpdatePosition(req.Bucket, req.AssetName, req.CurrentValueEgp, req.Notes);

        _repo.AddHolding(item);
        await _unitOfWork.SaveChangesAsync(ct);
        return Ok(item);
    }

    [HttpPut("holdings/{id:int}")]
    public async Task<IActionResult> UpdateHolding(int id, [FromBody] HoldingRequest req, CancellationToken ct)
    {
        var userId = GetUserId();
        if (string.IsNullOrWhiteSpace(userId)) return Unauthorized();

        var item = await _repo.GetHoldingByIdAndUserAsync(id, userId, ct);
        if (item is null) return NotFound();
        if (string.IsNullOrWhiteSpace(req.AssetName) || req.CurrentValueEgp < 0)
            return BadRequest(new { message = "بيانات الأصل غير صالحة." });

        item.UpdatePosition(string.IsNullOrWhiteSpace(req.Bucket) ? item.Bucket : req.Bucket, req.AssetName, req.CurrentValueEgp, req.Notes);
        await _unitOfWork.SaveChangesAsync(ct);
        return Ok(item);
    }

    [HttpDelete("holdings/{id:int}")]
    public async Task<IActionResult> DeleteHolding(int id, CancellationToken ct)
    {
        var userId = GetUserId();
        if (string.IsNullOrWhiteSpace(userId)) return Unauthorized();

        var item = await _repo.GetHoldingByIdAndUserAsync(id, userId, ct);
        if (item is null) return NotFound();

        _repo.RemoveHolding(item);
        await _unitOfWork.SaveChangesAsync(ct);
        return NoContent();
    }
}
