using Meezan.Application.Features.Savings.Common.Helpers;
using Meezan.Domain.Entities.Assistant;
using Meezan.Domain.Entities.Money;
using Meezan.Domain.Entities.Users;
using Meezan.Domain.Enums.Money;
using Meezan.Infrastructure.Persistence.Sql;
using Meezan.Infrastructure.Persistence.Sql.Conventions;
using Meezan.Migrate.Old;
using Microsoft.EntityFrameworkCore;

namespace Meezan.Migrate.Moves;

/// <summary>What belongs to the users who were just added.</summary>
internal sealed class PersonalMove(MeezanDbContext context, MoveReport report, DateTime now)
{
    public async Task RunAsync(OldDatabase old, HashSet<string> newcomers, CancellationToken cancellationToken)
    {
        var stocks = await context.Stocks.ToDictionaryAsync(x => x.Ticker, x => x.Id, StringComparer.OrdinalIgnoreCase, cancellationToken);
        var funds = await context.Funds.ToDictionaryAsync(x => x.Code, x => x.Id, StringComparer.OrdinalIgnoreCase, cancellationToken);
        var codes = old.Funds.Where(x => x.Slug.Length > 0).DistinctBy(x => x.Slug).ToDictionary(x => x.Slug, x => x.Code, StringComparer.OrdinalIgnoreCase);
        foreach (var profile in old.Profiles.Where(x => newcomers.Contains(x.UserId)))
        {
            MoveFinances(profile);
            MoveFavourites(profile);
            MoveLessons(profile);
        }

        foreach (var byUser in old.Holdings.Where(x => newcomers.Contains(x.UserId)).GroupBy(x => x.UserId)) MoveHoldings(byUser.Key, byUser);

        void MoveFavourites(OldProfile profile)
        {
            foreach (var name in ProfileReader.Names(profile.FavoritesJson).Distinct(StringComparer.OrdinalIgnoreCase))
            {
                var code = codes.GetValueOrDefault(name, name);
                if (stocks.TryGetValue(name.TrimEnd('.'), out var stockId)) context.Add(Favourite.OfStock(profile.UserId, stockId, profile.UpdatedAtUtc));
                else if (funds.TryGetValue(code, out var fundId)) context.Add(Favourite.OfFund(profile.UserId, fundId, profile.UpdatedAtUtc));
                else
                {
                    report.Leave($"User {profile.UserId}: favourite '{name}' is neither a stock nor a fund now.");
                    continue;
                }

                report.Count("favourites");
            }
        }
    }

    private void MoveFinances(OldProfile profile)
    {
        if (ProfileReader.Read(profile.ProfileJson) is not { } found)
        {
            if (profile.ProfileJson is not ("" or "{}")) report.Leave($"User {profile.UserId}: the financial profile cannot be read.");
            return;
        }

        if (found.Answers.Count > 0)
        {
            var assessment = Assessment.Start(profile.UserId, 1, profile.UpdatedAtUtc);
            assessment.SaveAnswers(Meezan.Application.Features.Assistant.Common.Helpers.Assessments.Write(found.Answers), isComplete: false, profile.UpdatedAtUtc);
            context.Add(assessment);
            report.Count("investing answers");
        }

        if (found.Essentials is { } essentials)
        {
            var setup = MoneySetup.Create(profile.UserId, DateOnly.FromDateTime(now), now);
            setup.PlanEssentials(essentials, now);
            context.Add(setup);
            report.Count("planned essentials");
        }

        if (found.Cash is { } cash)
        {
            context.Add(SavingsAccount.Create(profile.UserId, SavingsKind.Cash, cash, null, null, false, now));
            report.Count("cash savings");
        }

        report.Leave($"User {profile.UserId}: income, instalments and debts are asked again. The old numbers do not say where the income comes from or when a payment is due.");
    }

    private void MoveLessons(OldProfile profile)
    {
        foreach (var slug in ProfileReader.Names(profile.CompletedLessonsJson).Distinct())
        {
            context.Add(new LessonProgress { UserId = profile.UserId, LessonSlug = slug, CompletedAt = profile.UpdatedAtUtc });
            report.Count("finished lessons");
        }
    }

    private void MoveHoldings(string userId, IEnumerable<OldHolding> holdings)
    {
        var accounts = new Dictionary<AssetClass, SavingsAccount>();
        foreach (var holding in holdings)
        {
            if (holding.CurrentValueEgp <= 0 || !TryParse(holding.Bucket, out var asset))
            {
                report.Leave($"User {userId}: a holding in '{holding.Bucket}' has no value or no matching class.");
                continue;
            }

            if (!accounts.TryGetValue(asset, out var account))
            {
                accounts[asset] = account = SavingsAccount.Create(userId, asset == AssetClass.Gold ? SavingsKind.Gold : SavingsKind.Funds, 0, SavingsPlaces.Of(asset), null, isMoneyMarket: asset == AssetClass.Fi, now);
                context.Add(account);
            }

            account.Change(holding.CurrentValueEgp, now);
            context.Add(Holding.Create(userId, asset, holding.CurrentValueEgp, DateOnly.FromDateTime(holding.UpdatedAtUtc), account, now));
            report.Count("holdings");
        }
    }

    private static bool TryParse(string bucket, out AssetClass asset)
    {
        foreach (var value in Enum.GetValues<AssetClass>())
        {
            if (!string.Equals(WireEnums.ToText(value), bucket.Trim(), StringComparison.OrdinalIgnoreCase)) continue;
            asset = value;
            return true;
        }

        asset = default;
        return false;
    }
}
