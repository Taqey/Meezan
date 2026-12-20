using Meezan.Application.Common.Interfaces.Persistence;
using Meezan.Application.Common.Interfaces.Repositories.Funds;
using Meezan.Domain.Entities;
using Meezan.Domain.Services;
using Meezan.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Meezan.Infrastructure.Funds.Classification;

internal static class FundClassificationBackupWriter
{
    public static async Task CaptureIfEmptyAsync(
        IFundClassificationBackupRepository backupRepo,
        IFundRepository fundRepo,
        IFundCategoryRepository catRepo,
        ApplicationDbContext db,
        IUnitOfWork uow,
        string performedBy,
        ClassificationMigrationReport report,
        ILogger logger,
        CancellationToken ct)
    {
        if (await backupRepo.HasAnyAsync(ct)) return;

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
        logger.LogInformation("Classification backup captured for {Count} funds", rows.Count);
    }
}
