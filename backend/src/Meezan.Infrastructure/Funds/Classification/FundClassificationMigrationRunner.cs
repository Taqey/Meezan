using Meezan.Application.Common.Interfaces.Persistence;
using Meezan.Application.Common.Interfaces.Repositories.Funds;
using Meezan.Domain.Entities;
using Meezan.Domain.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace Meezan.Infrastructure.Funds.Classification;

internal sealed class FundClassificationMigrationRunner
{
    private readonly FundClassificationService _owner;
    private readonly IServiceProvider _services;
    private readonly ILogger _logger;

    public FundClassificationMigrationRunner(FundClassificationService owner, IServiceProvider services, ILogger logger)
    {
        _owner = owner;
        _services = services;
        _logger = logger;
    }

    public async Task<ClassificationMigrationReport> EnsureSeedAndMigrateAsync(string performedBy, CancellationToken ct = default)
    {
        var report = new ClassificationMigrationReport();
        using var scope = _services.CreateScope();
        var sp = scope.ServiceProvider;
        var nodeRepo = sp.GetRequiredService<IFundClassificationNodeRepository>();
        var fundRepo = sp.GetRequiredService<IFundRepository>();
        var catRepo = sp.GetRequiredService<IFundCategoryRepository>();
        var catOverrideRepo = sp.GetRequiredService<IFundCategoryOverrideRepository>();
        var overrideRepo = sp.GetRequiredService<IFundClassificationOverrideRepository>();
        var logRepo = sp.GetRequiredService<IFundClassificationChangeLogRepository>();
        var backupRepo = sp.GetRequiredService<IFundClassificationBackupRepository>();
        var uow = sp.GetRequiredService<IUnitOfWork>();
        var db = sp.GetRequiredService<Meezan.Infrastructure.Persistence.ApplicationDbContext>();

        // 0. Backup (idempotent).
        await FundClassificationBackupWriter.CaptureIfEmptyAsync(
            backupRepo, fundRepo, catRepo, db, uow, performedBy, report, _logger, ct);

        // 1. Rename commodities → silver in FundTypeDefinitions (+ overrides + changelog refs).
        var typeDefsAll = await db.FundTypeDefinitions.IgnoreQueryFilters().ToListAsync(ct);
        var comm = typeDefsAll.FirstOrDefault(t => string.Equals(t.Slug, FundClassificationService.CommoditiesSlug, StringComparison.OrdinalIgnoreCase));
        var silverDef = typeDefsAll.FirstOrDefault(t => string.Equals(t.Slug, FundClassificationService.SilverSlug, StringComparison.OrdinalIgnoreCase));
        if (comm != null && silverDef == null)
        {
            comm.Slug = FundClassificationService.SilverSlug;
            if (comm.NameAr == "صندوق سلع" || comm.NameAr == "صندوق فضه") comm.NameAr = "صندوق فضة";
            if (comm.NameEn == "Commodities Fund" || comm.NameEn == "Silver Fund") comm.NameEn = "Silver Fund";
            comm.UpdatedAt = DateTime.UtcNow;
            comm.UpdatedBy = performedBy;
            await uow.SaveChangesAsync(ct);
            report.Notes.Add("FundTypeDefinitions: slug 'commodities' renamed to 'silver'.");
        }

        // 2. Seed tree (preserve edited names/order/visibility; never recreate deleted).
        report.SeedPerformed = await FundClassificationTreeSeeder.SeedAsync(
            nodeRepo, uow, performedBy, report, ct);

        // 3. Migrate assignments.
        var funds2 = (await fundRepo.GetAllAsync(ct)).Where(f => f.IsActive).ToList();
        var migCatOverrides = await db.FundCategoryOverrides.AsNoTracking().ToListAsync(ct);
        var migTypeOverrides = await db.FundTypeOverrides.AsNoTracking().ToListAsync(ct);
        var typeDefs2 = await db.FundTypeDefinitions.IgnoreQueryFilters().ToListAsync(ct);
        var typeById2 = typeDefs2.ToDictionary(t => t.Id);
        var cats2 = await catRepo.GetAllAsync(true, ct);
        var catById2 = cats2.ToDictionary(c => c.Id);
        var catBySlug = cats2.ToDictionary(c => c.Slug, StringComparer.OrdinalIgnoreCase);

        var ctx = await _owner.LoadContextAsync(ct);
        var changedCount = 0;
        foreach (var fund in funds2)
        {
            // Old effective path (type slug + manual/auto category slugs).
            var oldTypeSlug = FundLegacySlugClassifier.NormalizeCommoditySlug(FundTypeCatalog.SlugFor(fund.Type));
            var tOv = migTypeOverrides.FirstOrDefault(o => o.FundId == fund.Id);
            string? oldTypeOverride = tOv != null && typeById2.TryGetValue(tOv.FundTypeDefinitionId, out var otd)
                ? FundLegacySlugClassifier.NormalizeCommoditySlug(otd.Slug) : null;
            var fCat = migCatOverrides.Where(o => o.FundId == fund.Id && o.Action == OverrideAction.Include).ToList();
            var oldCats = string.Join(",", fCat.Where(o => catBySlug.ContainsKey(cats2.First(c => c.Id == o.CategoryId).Slug)).Select(o => cats2.First(c => c.Id == o.CategoryId).Slug).Distinct().OrderBy(s => s));

            // Determine new node:
            // a) manual type override → mapped top-level node.
            // b) manual index-category includes → corresponding index tree nodes (first valid).
            // c) manual active include → equity > active.
            // d) otherwise auto/SNDUK via resolver.
            int? targetNodeId = null;
            string reason;
            string source;
            if (tOv != null && typeById2.TryGetValue(tOv.FundTypeDefinitionId, out var mtd))
            {
                var slug = FundLegacySlugClassifier.NormalizeCommoditySlug(mtd.Slug);
                if (ctx.BySlug.TryGetValue(slug, out var tn) && !tn.IsDeleted)
                {
                    targetNodeId = tn.Id;
                    source = "Manual";
                    reason = $"نوع يدوي سابق: {slug}";
                }
                else { source = "Manual"; reason = $"نوع يدوي سابق '{slug}' غير صالح — أعيد للتلقائي"; targetNodeId = null; }
            }
            else
            {
                // Manual index includes?
                var manualIdx = fCat.Where(o => !string.Equals(o.CreatedBy, "AutoSync", StringComparison.OrdinalIgnoreCase)
                    && catById2.TryGetValue(o.CategoryId, out var cc) && FundLegacySlugClassifier.IsIndexCategorySlug(cc.Slug)).ToList();
                if (manualIdx.Count > 0)
                {
                    var cc = catBySlug[catBySlug.First(kv => manualIdx.Any(o => cats2.First(c => c.Id == o.CategoryId).Slug == kv.Key)).Key];
                    if (ctx.BySlug.TryGetValue(cc.Slug, out var inode) && !inode.IsDeleted)
                    {
                        targetNodeId = inode.Id;
                        source = "Manual";
                        reason = $"تصنيف مؤشر يدوي سابق: {cc.Slug}";
                    }
                    else { source = "Auto"; reason = "أعيد للتلقائي"; }
                }
                else
                {
                    var manualActive = fCat.Any(o => !string.Equals(o.CreatedBy, "AutoSync", StringComparison.OrdinalIgnoreCase)
                        && catById2.TryGetValue(o.CategoryId, out var ac) && string.Equals(ac.Slug, "actively-managed", StringComparison.OrdinalIgnoreCase));
                    if (manualActive && ctx.BySlug.TryGetValue("active", out var anode) && !anode.IsDeleted)
                    {
                        targetNodeId = anode.Id;
                        source = "Manual";
                        reason = "تضمين يدوي سابق في actively-managed";
                    }
                    else
                    {
                        var eff = FundClassificationService.ResolveEffective(fund, ctx);
                        if (eff.NodeId.HasValue) { targetNodeId = eff.NodeId; source = eff.Source; reason = eff.Reason; }
                        else { source = "None"; reason = eff.Reason; }
                    }
                }
            }

            // Persist manual assignments only (auto results are recomputed, not stored).
            if (string.Equals(source, "Manual", StringComparison.OrdinalIgnoreCase) && targetNodeId.HasValue)
            {
                var exist = await db.FundClassificationOverrides.FirstOrDefaultAsync(o => o.FundId == fund.Id && o.NodeId == targetNodeId.Value, ct);
                if (exist == null)
                {
                    await db.FundClassificationOverrides.AddAsync(new FundClassificationOverride
                    {
                        FundId = fund.Id,
                        NodeId = targetNodeId.Value,
                        Action = ClassificationOverrideAction.Include,
                        CreatedAt = DateTime.UtcNow,
                        CreatedBy = performedBy
                    }, ct);
                    await db.FundClassificationChangeLogs.AddAsync(new FundClassificationChangeLog
                    {
                        FundId = fund.Id,
                        NodeId = targetNodeId.Value,
                        Action = ClassificationChangeAction.ManualIncluded,
                        PerformedBy = performedBy,
                        Reason = "ترحيل: " + reason,
                        CreatedAt = DateTime.UtcNow
                    }, ct);
                }
            }

            // Report row when effective path changed.
            var newEff = await _owner.ResolveEffectiveWithOverrideAsync(fund, targetNodeId, source, ctx);
            var oldPath = oldTypeOverride ?? oldTypeSlug;
            if (!string.IsNullOrEmpty(oldCats)) oldPath += " + [" + oldCats + "]";
            if (!string.Equals(oldPath.Trim(), newEff.DisplayPathAr.Trim(), StringComparison.Ordinal)
                || !string.Equals((oldTypeOverride ?? oldTypeSlug), newEff.Slug, StringComparison.OrdinalIgnoreCase))
            {
                var brow = await db.FundClassificationBackups.FirstOrDefaultAsync(b => b.FundId == fund.Id, ct);
                if (brow != null)
                {
                    brow.NewPath = newEff.DisplayPathAr;
                    brow.MigrationReason = $"{source}: {reason}";
                }
                report.Changed.Add(new ChangedFund
                {
                    Code = fund.Code,
                    Name = fund.NameAr,
                    OldPath = oldPath,
                    NewPath = newEff.DisplayPathAr,
                    Reason = $"{source}: {reason}"
                });
                changedCount++;
                if (string.Equals(newEff.Slug, FundClassificationService.UnclassifiedSlug, StringComparison.OrdinalIgnoreCase))
                    report.UnclassifiedEquity.Add($"{fund.Code} — {fund.NameAr}");
            }
        }

        await uow.SaveChangesAsync(ct);

        // 4. Commodities → silver counts.
        var commFunds = funds2.Where(f => f.Type == FundType.Commodities).ToList();
        report.CommoditiesRenamed = commFunds.Count;
        report.CommoditiesFunds = commFunds.Select(f => $"{f.Code} — {f.NameAr}").OrderBy(s => s).ToList();

        // 5. Retire old index/active categories (keep Sharia + custom). Only after migration.
        string[] retiredSlugs = ["index-egx30", "index-egx33", "index-egx70", "index-egx100", "tracks-egx35", "actively-managed"];
        foreach (var slug in retiredSlugs)
        {
            if (catBySlug.TryGetValue(slug, out var c) && !c.IsDeleted)
            {
                c.IsDeleted = true;
                c.DeletedAt = DateTime.UtcNow;
                c.DeletedReason = "Retired by classification-tree migration; assignments migrated to tree nodes.";
                c.UpdatedAt = DateTime.UtcNow;
                c.UpdatedBy = performedBy;
                catRepo.Update(c);
                report.Notes.Add($"Retired old category '{slug}'.");
            }
        }
        await uow.SaveChangesAsync(ct);

        _logger.LogInformation("Classification seed+migrate done: backup={Backup}, changed={Changed}, silver={Silver}",
            report.BackupRows, changedCount, report.CommoditiesRenamed);
        return report;
    }
}