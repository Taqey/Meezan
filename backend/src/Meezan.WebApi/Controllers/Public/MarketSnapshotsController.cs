using MediatR;
using Meezan.Application.Features.Market.Commands.RefreshMarketSnapshots;
using Meezan.Application.Features.Market.DTOs;
using Meezan.Application.Features.Market.Queries.GetMarketSnapshots;
using Meezan.WebApi.Common;
using Meezan.WebApi.Extensions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OutputCaching;

namespace Meezan.WebApi.Controllers.Public;

[ApiController]
[Route("api/market-snapshots")]
public class MarketSnapshotsController : ControllerBase
{
    private readonly ISender _sender;
    private readonly IOutputCacheStore _outputCache;

    public MarketSnapshotsController(ISender sender, IOutputCacheStore outputCache)
    {
        _sender = sender;
        _outputCache = outputCache;
    }

    /// <summary>
    /// Returns the latest-good published quotes (Mubasher) for indices and
    /// sectors. Empty when no successful fetch has run yet — callers fall back
    /// to computed values.
    /// </summary>
    [HttpGet]
    [OutputCache(PolicyName = WebApiPerformanceExtensions.MarketRead60Policy)]
    [ProducesResponseType(typeof(List<MarketSnapshotDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll(CancellationToken cancellationToken)
    {
        var result = await _sender.Send(new GetMarketSnapshotsQuery(), cancellationToken);
        return result.ToActionResult();
    }

    /// <summary>
    /// Triggers a snapshots refresh on demand (same job the scheduler runs).
    /// </summary>
    [HttpPost("refresh")]
    [Authorize(Policy = "AdminOnly")]
    [ProducesResponseType(typeof(RefreshMarketSnapshotsResultDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Refresh(CancellationToken cancellationToken)
    {
        var result = await _sender.Send(new RefreshMarketSnapshotsCommand(), cancellationToken);
        if (result.IsSuccess)
        {
            await _outputCache.EvictByTagAsync(WebApiPerformanceExtensions.MarketCacheTag, cancellationToken);
        }
        return result.ToActionResult();
    }
}
