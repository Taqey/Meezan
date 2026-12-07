using MediatR;
using Meezan.Application.Features.Funds.Listing.Dtos;
using Meezan.Application.Features.Funds.Listing.Queries.GetFunds;
using Microsoft.AspNetCore.Mvc;

namespace Meezan.WebApi.Controllers.Public;

[ApiController]
[Route("api/public/assistant")]
public class AssistantRecommendController : ControllerBase
{
    private readonly ISender _sender;

    public AssistantRecommendController(ISender sender)
    {
        _sender = sender;
    }

    public sealed record RecommendFundsRequest(List<string> Buckets, bool HalalOnly = true);

    /// <summary>
    /// Recommends a distinct #1 ranked fund for each requested portfolio bucket
    /// (fi, core, gold, sat) without duplicating a fund across buckets.
    /// </summary>
    [HttpPost("recommend-funds")]
    public async Task<IActionResult> RecommendFunds([FromBody] RecommendFundsRequest req, CancellationToken ct)
    {
        var requested = req.Buckets?
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .Take(10)
            .ToList() ?? new List<string>();
        if (requested.Count == 0)
            return Ok(new { recommendations = Array.Empty<object>() });

        // Fetch top 120 funds sorted by 1-year return descending via MediatR (honors effective classification).
        var res = await _sender.Send(new GetFundsQuery
        {
            IsIslamic = req.HalalOnly ? true : null,
            SortBy = "return1Y",
            SortDir = "desc",
            Page = 1,
            PageSize = 120
        }, ct);

        if (!res.IsSuccess)
            return Ok(new { recommendations = Array.Empty<object>() });

        var pool = res.Value.Items;
        var usedIds = new HashSet<int>();
        var output = new List<object>();

        foreach (var bucket in requested)
        {
            var match = PickForBucket(bucket.ToLowerInvariant(), pool, usedIds);
            if (match is not null)
            {
                usedIds.Add(match.Id);
                output.Add(new { bucket, fund = match });
            }
        }

        return Ok(new { recommendations = output });
    }

    private static FundListItemDto? PickForBucket(string bucket, List<FundListItemDto> pool, HashSet<int> usedIds)
    {
        var preferredSlugs = bucket switch
        {
            "fi" => new[] { "money_market", "fixed_income", "capital_preservation" },
            "gold" => new[] { "gold", "commodities" },
            "sat" => new[] { "equity", "index", "balanced" },
            _ => new[] { "equity", "index", "balanced" } // core
        };

        foreach (var slug in preferredSlugs)
        {
            var candidate = pool.FirstOrDefault(f =>
                !usedIds.Contains(f.Id) &&
                string.Equals(f.TypeSlug, slug, StringComparison.OrdinalIgnoreCase));
            if (candidate is not null) return candidate;
        }

        return pool.FirstOrDefault(f => !usedIds.Contains(f.Id));
    }
}
