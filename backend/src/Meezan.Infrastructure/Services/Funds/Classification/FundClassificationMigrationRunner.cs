using System.Text.Json;
using Meezan.Application.Common.Interfaces.Persistence;
using Meezan.Application.Common.Interfaces.Repositories.Funds;
using Meezan.Domain.Entities;
using Meezan.Domain.Models;
using Meezan.Domain.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace Meezan.Infrastructure.Services.Funds.Classification;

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
        if (!await backupRepo.HasAnyAsync(ct))
        {
            var funds = await fundRepo.GetAllAsync(ct);
            var cats = await catRepo.GetAllAsync(true, ct);
            var catById = cats.ToDictionary(c => c.Id);
            var allCatOverrides = await db.FundCategoryOverrides.AsNoTracking().ToListAsync(ct);
            var allTypeOverrides = await db.FundTypeOverrides.AsNoTracking().ToListAsync(ct);
            var typeDefs = await db.FundTypeDefinitions.AsNoTracking().ToListAsync(ct);
            var typeById = typeDefs.ToDictionary(t => t.Id);
            var rows = new List<FundClassificationBackup>();
            foreach (var f in funds.Where(f => f.IsActive))
            {
                var fCat = allCatOverrides.Where(o => o.FundId == f.Id).ToList();
                string CatSlugs(IEnumerable<FundCategoryOverride> os)
                    => string.Join(",", os.Where(o => o.Action == OverrideAction.Include && catById.TryGetValue(o.CategoryId, out var c) && !c.IsDeleted).Select(o => catById[o.CategoryId].Slug).Distinct().OrderBy(s => s));
                var manualInc = fCat.Where(o => o.Action == OverrideAction.Include && !string.Equals(o.CreatedBy, "AutoSync", StringComparison.OrdinalIgnoreCase)).ToList();
                var manualExc = fCat.Where(o => o.Action == OverrideAction.Exclude && !string.Equals(o.CreatedBy, "AutoSync", StringComparison.OrdinalIgnoreCase)).ToList();
                var tOverride = allTypeOverrides.FirstOrDefault(o => o.FundId == f.Id);
                rows.Add(new FundClassificationBackup
                {
                    FundId = f.Id,
                    FundCode = f.Code,
                    FundNameAr = f.NameAr,
                    FundNameEn = f.NameEn,
                    OldType = (int)f.Type,
                    OldTypeSlug = FundTypeCatalog.SlugFor(f.Type),
                    OldTypeOverrideSlug = tOverride != null && typeById.TryGetValue(tOverride.FundTypeDefinitionId, out var td) ? td.Slug : null,
                    OldCategorySlugs = CatSlugs(fCat),
                    OldManualIncludeSlugs = string.Join(",", manualInc.Where(o => catById.ContainsKey(o.CategoryId)).Select(o => catById[o.CategoryId].Slug).Distinct().OrderBy(s => s)),
                    OldManualExcludeSlugs = string.Join(",", manualExc.Where(o => catById.ContainsKey(o.CategoryId)).Select(o => catById[o.CategoryId].Slug).Distinct().OrderBy(s => s)),
                    BackedUpAt = DateTime.UtcNow,
                    BackedUpBy = performedBy
                });
            }
            await backupRepo.AddRangeAsync(rows, ct);
            await uow.SaveChangesAsync(ct);
            report.BackupPerformed = true;
            report.BackupRows = rows.Count;
            _logger.LogInformation("Classification backup captured for {Count} funds", rows.Count);
        }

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
        var existing = await nodeRepo.GetAllAsync(true, ct);
        var bySlug = existing.ToDictionary(n => n.Slug, StringComparer.OrdinalIgnoreCase);
        bool seedChanged = false;

        // Handle legacy 'commodities' tree node if present (from earlier partial work).
        if (bySlug.TryGetValue(FundClassificationService.CommoditiesSlug, out var legacyComm) && !bySlug.ContainsKey(FundClassificationService.SilverSlug))
        {
            legacyComm.Slug = FundClassificationService.SilverSlug;
            if (legacyComm.NameAr == "صندوق سلع" || legacyComm.NameAr == "صندوق فضه") legacyComm.NameAr = "صندوق فضة";
            if (legacyComm.NameEn == "Commodities Fund" || legacyComm.NameEn == "Silver Fund") legacyComm.NameEn = "Silver Fund";
            legacyComm.UpdatedAt = DateTime.UtcNow;
            legacyComm.UpdatedBy = performedBy;
            nodeRepo.Update(legacyComm);
            seedChanged = true;
            report.Notes.Add("Tree: legacy 'commodities' node renamed to 'silver'.");
        }

        foreach (var seed in FundClassificationService.SeedTree)
        {
            if (bySlug.TryGetValue(seed.Slug, out var cur))
            {
                bool touched = false;
                // Backfill structural/optional fields only when empty; never overwrite names/order/visibility.
                if (cur.Level != seed.Level)
                {
                    // Recompute level from parent chain instead of trusting stale data.
                    cur.Level = seed.Level;
                    touched = true;
                }
                if (string.IsNullOrWhiteSpace(cur.ChildrenLabelAr)) { cur.ChildrenLabelAr = seed.ChildrenLabelAr; touched = true; }
                if (string.IsNullOrWhiteSpace(cur.ChildrenLabelEn)) { cur.ChildrenLabelEn = seed.ChildrenLabelEn; touched = true; }
                if (string.IsNullOrWhiteSpace(cur.AutoRuleJson) && !string.IsNullOrWhiteSpace(seed.AutoRuleJson)) { cur.AutoRuleJson = seed.AutoRuleJson; touched = true; }
                if (touched) { cur.UpdatedAt = DateTime.UtcNow; cur.UpdatedBy = performedBy; nodeRepo.Update(cur); seedChanged = true; }
                continue;
            }
            // Never recreate deleted nodes: 'unknown' stays deleted.
            if (string.Equals(seed.Slug, "unknown", StringComparison.OrdinalIgnoreCase))
            {
                if (!bySlug.ContainsKey("unknown"))
                {
                    var now = DateTime.UtcNow;
                    var deleted = new FundClassificationNode
                    {
                        Slug = "unknown",
                        NameAr = "غير محدد",
                        NameEn = "Unclassified",
                        Level = seed.Level,
                        ParentId = null,
                        Icon = string.Empty,
                        Color = string.Empty,
                        DisplayOrder = 99,
                        IsVisible = false,
                        IsDeleted = true,
                        DeletedAt = now,
                        DeletedReason = "Legacy top-level node retired by classification-tree migration.",
                        RequiresChildSelection = false,
                        ChildrenLabelAr = "التصنيف الفرعي",
                        ChildrenLabelEn = "Sub classification",
                        AutoRuleJson = string.Empty,
                        AutoClassificationEnabled = false,
                        CreatedAt = now,
                        UpdatedAt = now,
                        CreatedBy = performedBy,
                        UpdatedBy = performedBy
                    };
                    await nodeRepo.AddAsync(deleted, ct);
                    bySlug["unknown"] = deleted;
                    seedChanged = true;
                }
                continue;
            }
            int? parentId = null;
            if (seed.ParentSlug != null)
            {
                if (!bySlug.TryGetValue(seed.ParentSlug, out var parent))
                    continue; // parent not seeded yet; handled by level-ordered loop below
                // Parent must already be persisted (real Id) — the seed loop below
                // inserts level by level and saves between levels.
                if (parent.Id <= 0) continue;
                parentId = parent.Id;
            }
            var now2 = DateTime.UtcNow;
            var node = new FundClassificationNode
            {
                Slug = seed.Slug,
                NameAr = seed.NameAr,
                NameEn = seed.NameEn,
                Level = seed.Level,
                ParentId = parentId,
                Icon = string.Empty,
                Color = string.Empty,
                DisplayOrder = seed.DisplayOrder,
                IsVisible = seed.IsVisible,
                IsDeleted = false,
                RequiresChildSelection = seed.RequiresChildSelection,
                ChildrenLabelAr = seed.ChildrenLabelAr,
                ChildrenLabelEn = seed.ChildrenLabelEn,
                AutoRuleJson = seed.AutoRuleJson,
                AutoClassificationEnabled = true,
                CreatedAt = now2,
                UpdatedAt = now2,
                CreatedBy = performedBy,
                UpdatedBy = performedBy
            };
            await nodeRepo.AddAsync(node, ct);
            bySlug[seed.Slug] = node;
            seedChanged = true;
        }

        if (seedChanged)
        {
            await uow.SaveChangesAsync(ct);
            // Refresh ids/parents (children added before parents flushed need ParentId fix-up).
            existing = await nodeRepo.GetAllAsync(true, ct);
            bySlug = existing.ToDictionary(n => n.Slug, StringComparer.OrdinalIgnoreCase);
            foreach (var seed in FundClassificationService.SeedTree.Where(s => s.ParentSlug != null))
            {
                if (bySlug.TryGetValue(seed.Slug, out var n) && bySlug.TryGetValue(seed.ParentSlug!, out var p) && n.ParentId != p.Id)
                {
                    n.ParentId = p.Id;
                    n.Level = seed.Level;
                    n.UpdatedAt = DateTime.UtcNow;
                    n.UpdatedBy = performedBy;
                    nodeRepo.Update(n);
                }
            }
            await uow.SaveChangesAsync(ct);
            existing = await nodeRepo.GetAllAsync(true, ct);
            bySlug = existing.ToDictionary(n => n.Slug, StringComparer.OrdinalIgnoreCase);
        }

        // Retired 'unknown' tombstone: the legacy top-level node stays soft-deleted
        // (never recreated by sync/seed) so its slug remains blocked from reuse.
        if (!bySlug.ContainsKey("unknown"))
        {
            var now3 = DateTime.UtcNow;
            await nodeRepo.AddAsync(new FundClassificationNode
            {
                Slug = "unknown",
                NameAr = "غير محدد",
                NameEn = "Unclassified",
                Level = 0,
                ParentId = null,
                Icon = string.Empty,
                Color = string.Empty,
                DisplayOrder = 99,
                IsVisible = false,
                IsDeleted = true,
                DeletedAt = now3,
                DeletedReason = "Legacy top-level node retired by classification-tree migration.",
                RequiresChildSelection = false,
                ChildrenLabelAr = "التصنيف الفرعي",
                ChildrenLabelEn = "Sub classification",
                AutoRuleJson = string.Empty,
                AutoClassificationEnabled = false,
                CreatedAt = now3,
                UpdatedAt = now3,
                CreatedBy = performedBy,
                UpdatedBy = performedBy
            }, ct);
            await uow.SaveChangesAsync(ct);
            existing = await nodeRepo.GetAllAsync(true, ct);
            bySlug = existing.ToDictionary(n => n.Slug, StringComparer.OrdinalIgnoreCase);
        }

        report.SeedPerformed = seedChanged;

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
            var oldTypeSlug = FundTypeCatalog.SlugFor(fund.Type);
            if (string.Equals(oldTypeSlug, FundClassificationService.CommoditiesSlug, StringComparison.OrdinalIgnoreCase)) oldTypeSlug = FundClassificationService.SilverSlug;
            var tOv = migTypeOverrides.FirstOrDefault(o => o.FundId == fund.Id);
            string? oldTypeOverride = tOv != null && typeById2.TryGetValue(tOv.FundTypeDefinitionId, out var otd)
                ? (string.Equals(otd.Slug, FundClassificationService.CommoditiesSlug, StringComparison.OrdinalIgnoreCase) ? FundClassificationService.SilverSlug : otd.Slug) : null;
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
                var slug = string.Equals(mtd.Slug, FundClassificationService.CommoditiesSlug, StringComparison.OrdinalIgnoreCase) ? FundClassificationService.SilverSlug : mtd.Slug;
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
                    && catById2.TryGetValue(o.CategoryId, out var cc) && IsIndexCategorySlug(cc.Slug)).ToList();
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

    private static bool IsIndexCategorySlug(string slug)
        => string.Equals(slug, "index-egx30", StringComparison.OrdinalIgnoreCase)
        || string.Equals(slug, "index-egx33", StringComparison.OrdinalIgnoreCase)
        || string.Equals(slug, "index-egx70", StringComparison.OrdinalIgnoreCase)
        || string.Equals(slug, "index-egx100", StringComparison.OrdinalIgnoreCase)
        || string.Equals(slug, "tracks-egx35", StringComparison.OrdinalIgnoreCase);
}