using Meezan.Domain.Entities.Funds;
using Meezan.Domain.Enums.Funds;
using Meezan.Infrastructure.Persistence.Sql;
using Meezan.Migrate.Old;
using Meezan.Seed.Reference;
using Microsoft.EntityFrameworkCore;

namespace Meezan.Migrate.Moves;

/// <summary>Names and classes that a person changed. The names the owner approved in December win over older ones.</summary>
internal sealed class FundMove(MeezanDbContext context, MoveReport report, DateTime now)
{
    private const int Include = 1;

    /// <summary>Equity funds without a class.</summary>
    private const string Unsorted = "equity";

    public async Task RunAsync(OldDatabase old, CancellationToken cancellationToken)
    {
        var funds = await context.Funds.Include(x => x.Category).ToDictionaryAsync(x => x.Code, StringComparer.OrdinalIgnoreCase, cancellationToken);
        foreach (var fund in old.Funds.Where(x => x.IsNameManuallyEdited && x.DisplayName.Length is > 0 and <= 100))
        {
            if (!funds.TryGetValue(fund.Code, out var target)) report.Leave($"Fund {fund.Code}: not in the new database.");
            else if (target.DisplayName is not null) continue;
            else
            {
                target.DisplayName = fund.DisplayName;
                report.Count("fund display names");
            }
        }

        var ids = await context.FundCategories.ToDictionaryAsync(x => x.Slug, x => x.Id, cancellationToken);
        var (categories, chosen) = (FundCategoryMap.Create(ids), FundCategoryMap.OwnerChoices(ids));
        foreach (var last in old.FundClasses.GroupBy(x => x.Code).Select(x => x.MaxBy(o => o.Id)!).Where(x => x.Action == Include))
        {
            if (!funds.TryGetValue(last.Code, out var fund) || !categories.TryGetValue(last.Slug, out var categoryId))
            {
                report.Leave($"Fund {last.Code}: class '{last.Slug}' has no place in the new tree, or the fund is gone.");
                continue;
            }

            if (categoryId == ids[Unsorted] && chosen.ContainsKey(fund.Code)) continue; // The owner gave it a class after the old site left it without one.
            if (fund.Category is { Origin: AssignmentOrigin.Manual } && fund.Category.FundCategoryId == categoryId) continue;
            fund.Category ??= new FundCategoryAssignment();
            (fund.Category.FundCategoryId, fund.Category.Origin) = (categoryId, AssignmentOrigin.Manual);
            (fund.Category.AssignedBy, fund.Category.AssignedAt) = (last.CreatedBy.Length is > 0 and <= 256 ? last.CreatedBy : null, now);
            report.Count("manual fund classes");
        }
    }
}
