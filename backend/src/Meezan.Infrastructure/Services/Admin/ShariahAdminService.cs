using Dapper;
using Meezan.Application.Common.Interfaces.Admin;
using Meezan.Application.Common.Interfaces.Persistence;
using Meezan.Application.Common.Results;
using Meezan.Application.Common.Services.Shariah;
using Meezan.Domain.Entities;
using Meezan.Domain.Enums;
using Meezan.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Meezan.Infrastructure.Services.Admin;

public sealed class ShariahAdminService : IShariahAdminService
{
    private readonly ISqlConnectionFactory _connectionFactory;
    private readonly ApplicationDbContext _context;

    public ShariahAdminService(ISqlConnectionFactory connectionFactory, ApplicationDbContext context)
    {
        _connectionFactory = connectionFactory;
        _context = context;
    }

    public async Task<Result<AdminShariahOpinionsResponse>> GetOpinionsAsync(string ticker, CancellationToken ct = default)
    {
        var normalized = ticker.Trim().ToUpperInvariant();
        using var conn = await _connectionFactory.CreateOpenConnectionAsync(ct);

        const string stockSql = "SELECT TOP (1) Id, Ticker FROM Stocks WHERE UPPER(Ticker) = @Ticker";
        var stock = await conn.QueryFirstOrDefaultAsync<(int Id, string Ticker)>(
            new CommandDefinition(stockSql, new { Ticker = normalized }, cancellationToken: ct));

        if (stock.Id == 0)
            return Result.Failure<AdminShariahOpinionsResponse>(Error.NotFound("Stock.NotFound", $"Stock '{normalized}' not found."));

        const string opinionsSql = """
            SELECT Id, SourceKey, Status, Percentage, Note, SourceLastUpdated, FetchedAt
            FROM ShariahSourceOpinions
            WHERE StockId = @StockId
            ORDER BY SourceKey
            """;

        var rows = await conn.QueryAsync<OpinionRow>(
            new CommandDefinition(opinionsSql, new { StockId = stock.Id }, cancellationToken: ct));

        var items = rows.Select(o => new AdminShariahOpinionItem(
            o.Id,
            ((ShariahSourceKey)o.SourceKey).ToString(),
            o.Status,
            o.Percentage,
            o.Note,
            o.SourceLastUpdated,
            o.FetchedAt)).ToList();

        return Result.Success(new AdminShariahOpinionsResponse(stock.Ticker, items));
    }

    public async Task<Result<AdminShariahOpinionItem>> UpsertOpinionAsync(
        string ticker, string sourceKey, string? status, decimal? percentage, string? note, CancellationToken ct = default)
    {
        if (!Enum.TryParse<ShariahSourceKey>(sourceKey, true, out var parsedKey))
            return Result.Failure<AdminShariahOpinionItem>(Error.Validation("Shariah.InvalidSourceKey", "Invalid ShariahSourceKey."));

        var normalized = ticker.Trim().ToUpperInvariant();
        var stock = await _context.Stocks.FirstOrDefaultAsync(s => s.Ticker == normalized, ct);
        if (stock is null)
            return Result.Failure<AdminShariahOpinionItem>(Error.NotFound("Stock.NotFound", $"Stock '{normalized}' not found."));

        var opinion = await _context.ShariahSourceOpinions
            .FirstOrDefaultAsync(o => o.StockId == stock.Id && o.SourceKey == parsedKey, ct);

        var now = DateTime.UtcNow;
        if (opinion is null)
        {
            opinion = new ShariahSourceOpinion
            {
                StockId = stock.Id,
                SourceKey = parsedKey,
                Status = string.IsNullOrWhiteSpace(status) ? null : status.Trim(),
                Percentage = percentage,
                Note = note?.Trim(),
                SourceLastUpdated = now,
                FetchedAt = now
            };
            _context.ShariahSourceOpinions.Add(opinion);
        }
        else
        {
            opinion.Status = string.IsNullOrWhiteSpace(status) ? null : status.Trim();
            opinion.Percentage = percentage;
            opinion.Note = note?.Trim();
            opinion.SourceLastUpdated = now;
            opinion.FetchedAt = now;
        }

        await _context.SaveChangesAsync(ct);
        return Result.Success(new AdminShariahOpinionItem(
            opinion.Id,
            opinion.SourceKey.ToString(),
            opinion.Status,
            opinion.Percentage,
            opinion.Note,
            opinion.SourceLastUpdated,
            opinion.FetchedAt));
    }

    public async Task<Result<ShariahOverridesDto>> GetOverridesAsync(string ticker, CancellationToken ct = default)
    {
        var stock = await _context.Stocks
            .AsNoTracking()
            .Include(s => s.ShariahMetrics)
            .FirstOrDefaultAsync(s => s.Ticker.ToUpper() == ticker.Trim().ToUpper(), ct);

        if (stock is null)
            return Result.Failure<ShariahOverridesDto>(Error.NotFound("Stock.NotFound", "Stock not found."));
        if (stock.ShariahMetrics is null)
            return Result.Failure<ShariahOverridesDto>(Error.NotFound("ShariahMetrics.NotFound", "No Shariah metrics found for this stock."));

        return Result.Success(ToDto(stock.Ticker, stock.ShariahMetrics));
    }

    public async Task<Result<ShariahOverridesDto>> SaveOverridesAsync(
        string ticker, SaveShariahOverridesRequest request, CancellationToken ct = default)
    {
        if (request.HaramRevenuePercentageOverride is < 0 or > 100)
            return Result.Failure<ShariahOverridesDto>(Error.Validation("Shariah.InvalidHaramPct", "Haram revenue percentage must be between 0 and 100."));
        if (request.LoansPercentageOverride is < 0 or > 100)
            return Result.Failure<ShariahOverridesDto>(Error.Validation("Shariah.InvalidLoansPct", "Loans/interest percentage must be between 0 and 100."));

        var stock = await _context.Stocks
            .Include(s => s.ShariahMetrics)
            .Include(s => s.ShariahCompliance)
            .FirstOrDefaultAsync(s => s.Ticker.ToUpper() == ticker.Trim().ToUpper(), ct);

        if (stock is null)
            return Result.Failure<ShariahOverridesDto>(Error.NotFound("Stock.NotFound", "Stock not found."));
        var metrics = stock.ShariahMetrics;
        if (metrics is null)
            return Result.Failure<ShariahOverridesDto>(Error.NotFound("ShariahMetrics.NotFound", "No Shariah metrics found for this stock."));

        var oldRevenue = metrics.EffectiveHaramRevenuePercentage;
        var oldDebt = metrics.EffectiveLoansPercentage;
        var oldActivity = metrics.EffectiveCoreActivityCompliant;

        metrics.CoreActivityCompliantOverride = request.CoreActivityCompliantOverride;
        metrics.CategoryArOverride = string.IsNullOrWhiteSpace(request.CategoryArOverride) ? null : request.CategoryArOverride.Trim();
        metrics.CategoryEnOverride = string.IsNullOrWhiteSpace(request.CategoryEnOverride) ? null : request.CategoryEnOverride.Trim();
        metrics.HaramRevenuePercentageOverride = request.HaramRevenuePercentageOverride;
        metrics.LoansPercentageOverride = request.LoansPercentageOverride;

        _context.StockShariahMetrics.Update(metrics);
        await RecomputeVerdictIfChangedAsync(stock, metrics, oldRevenue, oldDebt, oldActivity, ct);
        await _context.SaveChangesAsync(ct);

        return Result.Success(ToDto(stock.Ticker, metrics));
    }

    public async Task<Result<ShariahOverridesDto>> ResetOverrideAsync(string ticker, string fieldName, CancellationToken ct = default)
    {
        var stock = await _context.Stocks
            .Include(s => s.ShariahMetrics)
            .Include(s => s.ShariahCompliance)
            .FirstOrDefaultAsync(s => s.Ticker.ToUpper() == ticker.Trim().ToUpper(), ct);

        if (stock is null)
            return Result.Failure<ShariahOverridesDto>(Error.NotFound("Stock.NotFound", "Stock not found."));
        var metrics = stock.ShariahMetrics;
        if (metrics is null)
            return Result.Failure<ShariahOverridesDto>(Error.NotFound("ShariahMetrics.NotFound", "No Shariah metrics found for this stock."));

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
                return Result.Failure<ShariahOverridesDto>(Error.Validation("Shariah.UnknownField",
                    $"Unknown field '{fieldName}'. Valid fields: CoreActivityCompliant, CategoryAr, CategoryEn, HaramRevenuePercentage, LoansPercentage"));
        }

        _context.StockShariahMetrics.Update(metrics);
        await RecomputeVerdictIfChangedAsync(stock, metrics, oldRevenue, oldDebt, oldActivity, ct);
        await _context.SaveChangesAsync(ct);

        return Result.Success(ToDto(stock.Ticker, metrics));
    }

    private async Task RecomputeVerdictIfChangedAsync(
        Stock stock,
        StockShariahMetrics metrics,
        decimal? oldRevenue,
        decimal? oldDebt,
        bool? oldActivity,
        CancellationToken ct)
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
                .ToListAsync(ct);
            var member = await _context.IndexConstituents.AsNoTracking().AnyAsync(
                ic => ic.StockId == stock.Id && ic.Index != null
                    && (ic.Index.Code.ToUpper() == "EGX 33" || ic.Index.Code.ToUpper() == "EGX33" || ic.Index.Code.ToUpper() == "SHARIAH"),
                ct);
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
        EffectiveLoansPercentage: m.EffectiveLoansPercentage);

    private sealed class OpinionRow
    {
        public int Id { get; set; }
        public int SourceKey { get; set; }
        public string? Status { get; set; }
        public decimal? Percentage { get; set; }
        public string? Note { get; set; }
        public DateTime? SourceLastUpdated { get; set; }
        public DateTime FetchedAt { get; set; }
    }
}
