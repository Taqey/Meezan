using Meezan.Application.Common.Interfaces.Repositories.Funds;
using Meezan.Domain.Entities;
using Meezan.Domain.Services;
using Meezan.Infrastructure.Funds.Classification;
using Microsoft.Extensions.Logging;

namespace Meezan.Infrastructure.Funds.Sync;

/// <summary>
/// Seeds baseline auto-derived fund categories and evaluates per-fund auto-category
/// membership while respecting manual Include/Exclude overrides.
/// </summary>
public sealed class FundAutoCategorySynchronizer
{
    private readonly ILogger _logger;

    public FundAutoCategorySynchronizer(ILogger logger)
    {
        _logger = logger;
    }

    public async Task EnsureDefaultCategoriesAsync(
        IFundCategoryRepository categoryRepo,
        CancellationToken cancellationToken)
    {
        var all = await categoryRepo.GetAllAsync(true, cancellationToken);
        var bySlug = all.ToDictionary(c => c.Slug, StringComparer.OrdinalIgnoreCase);
        var now = DateTime.UtcNow;
        var added = 0;

        foreach (var def in FundAutoClassification.Defaults)
        {
            // Never recreate a deleted category and never rename an existing one:
            // the slug is the stable identity.
            if (bySlug.ContainsKey(def.Slug))
                continue;

            var category = new FundCategory
            {
                NameAr = def.NameAr,
                NameEn = def.NameEn,
                Slug = def.Slug,
                Icon = string.Empty,
                Color = string.Empty,
                IsAutoDerived = true,
                AutoRuleJson = def.AutoRuleJson,
                IsVisible = true,
                DisplayOrder = def.DisplayOrder,
                IsDeleted = false,
                CreatedAt = now,
                UpdatedAt = now,
                CreatedBy = "AutoSync",
                UpdatedBy = "AutoSync"
            };
            await categoryRepo.AddAsync(category, cancellationToken);
            bySlug[def.Slug] = category;
            added++;
        }

        if (added > 0)
            _logger.LogInformation("Seeded {Count} baseline fund categories", added);
    }

    public async Task AutoDeriveCategoriesAsync(
        Fund fund,
        IFundCategoryRepository categoryRepo,
        IFundCategoryOverrideRepository overrideRepo,
        CancellationToken cancellationToken)
    {
        var categories = await categoryRepo.GetAllAsync(true, cancellationToken);
        var existingOverrides = await overrideRepo.GetByFundIdAsync(fund.Id, cancellationToken);

        // Only rows created by a human count as manual; rows created by AutoSync
        // are the recalculable auto-derived part and may be refreshed.
        var manualIncludes = existingOverrides
            .Where(o => o.Action == OverrideAction.Include && o.CreatedBy != "AutoSync")
            .Select(o => o.CategoryId)
            .ToHashSet();
        var manualExcludes = existingOverrides
            .Where(o => o.Action == OverrideAction.Exclude && o.CreatedBy != "AutoSync")
            .Select(o => o.CategoryId)
            .ToHashSet();

        foreach (var category in categories.Where(c => c.IsVisible && !c.IsDeleted && c.IsAutoDerived))
        {
            if (manualExcludes.Contains(category.Id))
                continue;

            var shouldInclude = manualIncludes.Contains(category.Id)
                || FundAutoClassification.Evaluate(fund, category.AutoRuleJson, out _);

            var existingOverride = existingOverrides.FirstOrDefault(o => o.CategoryId == category.Id);

            if (shouldInclude && existingOverride == null)
            {
                await overrideRepo.AddAsync(new FundCategoryOverride
                {
                    FundId = fund.Id,
                    CategoryId = category.Id,
                    Action = OverrideAction.Include,
                    CreatedAt = DateTime.UtcNow,
                    CreatedBy = "AutoSync"
                }, cancellationToken);
            }
            else if (!shouldInclude
                && existingOverride is { Action: OverrideAction.Include, CreatedBy: "AutoSync" })
            {
                overrideRepo.Delete(existingOverride);
            }
        }
    }
}
