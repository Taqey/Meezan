using Meezan.Application.Common.Interfaces.Persistence;
using Meezan.Application.Common.Interfaces.Repositories.Funds;
using Meezan.Domain.Entities;

namespace Meezan.Infrastructure.Funds.Classification;

internal static class FundClassificationTreeSeeder
{
    public static async Task<bool> SeedAsync(
        IFundClassificationNodeRepository nodeRepo,
        IUnitOfWork uow,
        string performedBy,
        ClassificationMigrationReport report,
        CancellationToken ct)
    {
        var existing = await nodeRepo.GetAllAsync(true, ct);
        var bySlug = existing.ToDictionary(n => n.Slug, StringComparer.OrdinalIgnoreCase);
        bool seedChanged = false;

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
                if (cur.Level != seed.Level) { cur.Level = seed.Level; touched = true; }
                if (string.IsNullOrWhiteSpace(cur.ChildrenLabelAr)) { cur.ChildrenLabelAr = seed.ChildrenLabelAr; touched = true; }
                if (string.IsNullOrWhiteSpace(cur.ChildrenLabelEn)) { cur.ChildrenLabelEn = seed.ChildrenLabelEn; touched = true; }
                if (string.IsNullOrWhiteSpace(cur.AutoRuleJson) && !string.IsNullOrWhiteSpace(seed.AutoRuleJson)) { cur.AutoRuleJson = seed.AutoRuleJson; touched = true; }
                if (touched) { cur.UpdatedAt = DateTime.UtcNow; cur.UpdatedBy = performedBy; nodeRepo.Update(cur); seedChanged = true; }
                continue;
            }

            if (string.Equals(seed.Slug, "unknown", StringComparison.OrdinalIgnoreCase))
            {
                if (!bySlug.ContainsKey("unknown"))
                {
                    var deleted = CreateUnknownTombstone(seed.Level, performedBy);
                    await nodeRepo.AddAsync(deleted, ct);
                    bySlug["unknown"] = deleted;
                    seedChanged = true;
                }
                continue;
            }

            int? parentId = null;
            if (seed.ParentSlug != null)
            {
                if (!bySlug.TryGetValue(seed.ParentSlug, out var parent) || parent.Id <= 0)
                    continue;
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

        if (!bySlug.ContainsKey("unknown"))
        {
            await nodeRepo.AddAsync(CreateUnknownTombstone(0, performedBy), ct);
            await uow.SaveChangesAsync(ct);
        }

        return seedChanged;
    }

    private static FundClassificationNode CreateUnknownTombstone(int level, string performedBy)
    {
        var now = DateTime.UtcNow;
        return new FundClassificationNode
        {
            Slug = "unknown",
            NameAr = "غير محدد",
            NameEn = "Unclassified",
            Level = level,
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
    }
}
