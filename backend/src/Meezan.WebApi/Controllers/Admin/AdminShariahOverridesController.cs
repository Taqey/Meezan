using Meezan.Application.Common.Services.Shariah;
using Meezan.Domain.Entities;
using Meezan.Infrastructure.Persistence;
using Meezan.WebApi.Models.Admin;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Meezan.WebApi.Controllers.Admin;

[ApiController]
[Route("api/admin/market-data")]
[Authorize(Roles = "Admin")]
public class AdminShariahOverridesController : ControllerBase
{
    private readonly ApplicationDbContext _context;

    public AdminShariahOverridesController(ApplicationDbContext context)
    {
        _context = context;
    }

    [HttpGet("{ticker}/shariah-overrides")]
    [ProducesResponseType(typeof(ShariahOverridesDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetShariahOverrides(
        [FromRoute] string ticker,
        CancellationToken cancellationToken)
    {
        var stock = await _context.Stocks
            .Include(s => s.ShariahMetrics)
            .FirstOrDefaultAsync(s => s.Ticker.ToUpper() == ticker.Trim().ToUpper(), cancellationToken);

        if (stock is null) return NotFound();
        if (stock.ShariahMetrics is null) return NotFound("No Shariah metrics found for this stock.");

        return Ok(ToDto(stock.Ticker, stock.ShariahMetrics));
    }

    [HttpPatch("{ticker}/shariah-overrides")]
    [ProducesResponseType(typeof(ShariahOverridesDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> SaveShariahOverrides(
        [FromRoute] string ticker,
        [FromBody] SaveShariahOverridesRequest request,
        CancellationToken cancellationToken)
    {
        if (request.HaramRevenuePercentageOverride is < 0 or > 100)
            return BadRequest("Haram revenue percentage must be between 0 and 100.");
        if (request.LoansPercentageOverride is < 0 or > 100)
            return BadRequest("Loans/interest percentage must be between 0 and 100.");

        var stock = await _context.Stocks
            .Include(s => s.ShariahMetrics)
            .Include(s => s.ShariahCompliance)
            .FirstOrDefaultAsync(s => s.Ticker.ToUpper() == ticker.Trim().ToUpper(), cancellationToken);

        if (stock is null) return NotFound();
        var metrics = stock.ShariahMetrics;
        if (metrics is null) return NotFound("No Shariah metrics found for this stock.");

        var oldRevenue = metrics.EffectiveHaramRevenuePercentage;
        var oldDebt = metrics.EffectiveLoansPercentage;
        var oldActivity = metrics.EffectiveCoreActivityCompliant;

        metrics.CoreActivityCompliantOverride = request.CoreActivityCompliantOverride;
        metrics.CategoryArOverride = string.IsNullOrWhiteSpace(request.CategoryArOverride) ? null : request.CategoryArOverride.Trim();
        metrics.CategoryEnOverride = string.IsNullOrWhiteSpace(request.CategoryEnOverride) ? null : request.CategoryEnOverride.Trim();
        metrics.HaramRevenuePercentageOverride = request.HaramRevenuePercentageOverride;
        metrics.LoansPercentageOverride = request.LoansPercentageOverride;

        _context.StockShariahMetrics.Update(metrics);
        await RecomputeVerdictIfChangedAsync(stock, metrics, oldRevenue, oldDebt, oldActivity, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);

        return Ok(ToDto(stock.Ticker, metrics));
    }

    [HttpDelete("{ticker}/shariah-overrides/{fieldName}")]
    [ProducesResponseType(typeof(ShariahOverridesDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> ResetShariahOverride(
        [FromRoute] string ticker,
        [FromRoute] string fieldName,
        CancellationToken cancellationToken)
    {
        var stock = await _context.Stocks
            .Include(s => s.ShariahMetrics)
            .Include(s => s.ShariahCompliance)
            .FirstOrDefaultAsync(s => s.Ticker.ToUpper() == ticker.Trim().ToUpper(), cancellationToken);

        if (stock is null) return NotFound();
        var metrics = stock.ShariahMetrics;
        if (metrics is null) return NotFound("No Shariah metrics found for this stock.");

        var oldRevenue = metrics.EffectiveHaramRevenuePercentage;
        var oldDebt = metrics.EffectiveLoansPercentage;
        var oldActivity = metrics.EffectiveCoreActivityCompliant;

        switch (fieldName.ToLowerInvariant())
        {
            case "coreactivitycompliant": metrics.CoreActivityCompliantOverride = null; break;
            case "categoryar": metrics.CategoryArOverride = null; break;
            case "categoryen": metrics.CategoryEnOverride = null; break;
            case "haramrevenuepercentage": metrics.HaramRevenuePercentageOverride = null; break;
            case "loanspercentage": metrics.LoansPercentageOverride = null; break;
            default:
                return BadRequest($"Unknown field '{fieldName}'. Valid fields: CoreActivityCompliant, CategoryAr, CategoryEn, HaramRevenuePercentage, LoansPercentage");
        }

        _context.StockShariahMetrics.Update(metrics);
        await RecomputeVerdictIfChangedAsync(stock, metrics, oldRevenue, oldDebt, oldActivity, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);

        return Ok(ToDto(stock.Ticker, metrics));
    }

    private async Task RecomputeVerdictIfChangedAsync(
        Stock stock,
        StockShariahMetrics metrics,
        decimal? oldRevenue,
        decimal? oldDebt,
        bool? oldActivity,
        CancellationToken cancellationToken)
    {
        if (stock.ShariahCompliance == null ||
            !ShariahVerdictService.HalalInputsChanged(
                oldRevenue, oldDebt, oldActivity,
                metrics.EffectiveHaramRevenuePercentage, metrics.EffectiveLoansPercentage, metrics.EffectiveCoreActivityCompliant))
        {
            return;
        }

        try
        {
            var verdict = ShariahVerdictService.ComputeForStock(metrics, stock.ShariahCompliance);
            ShariahVerdictService.TryApplyHalal(stock.ShariahCompliance, verdict);
            var opinions = await _context.ShariahSourceOpinions
                .Where(o => o.StockId == stock.Id)
                .ToListAsync(cancellationToken);
            var member = await _context.IndexConstituents.AsNoTracking().AnyAsync(
                ic => ic.StockId == stock.Id && ic.Index != null
                    && (ic.Index.Code.ToUpper() == "EGX 33" || ic.Index.Code.ToUpper() == "EGX33" || ic.Index.Code.ToUpper() == "SHARIAH"),
                cancellationToken);
            ShariahVerdictService.ApplyOverall(
                stock.ShariahCompliance, metrics.EffectiveCoreActivityCompliant, opinions, member);
            _context.ShariahCompliances.Update(stock.ShariahCompliance);
        }
        catch (Exception vex)
        {
            Console.WriteLine($"[Verdict] recompute failed for {stock.Ticker}: {vex.Message}");
        }
    }

    private static ShariahOverridesDto ToDto(string ticker, StockShariahMetrics m) => new(
        Ticker: ticker,
        FeedCoreActivityCompliant: m.CoreActivityCompliant,
        FeedCategoryAr: m.CategoryAr,
        FeedCategoryEn: m.CategoryEn,
        FeedHaramRevenuePercentage: m.HaramEarningsPercentage,
        FeedLoansPercentage: m.LoansPercentage,
        OverrideCoreActivityCompliant: m.CoreActivityCompliantOverride,
        OverrideCategoryAr: m.CategoryArOverride,
        OverrideCategoryEn: m.CategoryEnOverride,
        OverrideHaramRevenuePercentage: m.HaramRevenuePercentageOverride,
        OverrideLoansPercentage: m.LoansPercentageOverride,
        EffectiveCoreActivityCompliant: m.EffectiveCoreActivityCompliant,
        EffectiveCategoryAr: m.EffectiveCategoryAr,
        EffectiveCategoryEn: m.EffectiveCategoryEn,
        EffectiveHaramRevenuePercentage: m.EffectiveHaramRevenuePercentage,
        EffectiveLoansPercentage: m.EffectiveLoansPercentage
    );
}
