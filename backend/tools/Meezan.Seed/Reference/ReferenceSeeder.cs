using System.Text.Json;
using Meezan.Domain.App;
using Meezan.Domain.Assistant;
using Meezan.Domain.Market;
using Meezan.Domain.Money;
using Meezan.Infrastructure.Persistence.Sql;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace Meezan.Seed.Reference;

/// <summary>Everything that does not come from the market: categories, fund tree, sectors, texts, assumptions, gold.</summary>
internal sealed class ReferenceSeeder(MeezanDbContext sql, SourceFiles files, SeedLog log, DateTime now)
{
    private const string AdminRole = "Admin";

    /// <summary>Settings of the live site, and the assumption each one feeds.</summary>
    private static readonly (string Setting, string Key)[] FromSettings =
    [
        ("ASSISTANT_INFLATION_RATE", AssumptionKeys.Inflation),
        ("ASSISTANT_DEBT_REF_RATE", AssumptionKeys.ReferenceRate),
        ("ASSISTANT_DEBT_MARGIN", AssumptionKeys.DebtMargin),
        ("ASSISTANT_DTI_GREEN", AssumptionKeys.DtiSafe),
        ("ASSISTANT_DTI_YELLOW", AssumptionKeys.DtiCaution),
        ("ASSISTANT_DTI_ORANGE", AssumptionKeys.DtiHigh),
        ("PUBLIC_RISK_FREE_RATE_NET", AssumptionKeys.RiskFreeNet),
        ("PUBLIC_RISK_FREE_RATE_GROSS", AssumptionKeys.RiskFreeGross),
        ("ASSISTANT_RET_INDEX", AssumptionKeys.ReturnPrefix + "core"),
        ("ASSISTANT_RET_INDEX", AssumptionKeys.ReturnPrefix + "sat"),
        ("ASSISTANT_RET_FI", AssumptionKeys.ReturnPrefix + "fi"),
        ("ASSISTANT_RET_FI", AssumptionKeys.ReturnPrefix + "capital_preservation"),
        ("ASSISTANT_RET_GOLD", AssumptionKeys.ReturnPrefix + "gold")
    ];

    public async Task RunAsync(CancellationToken cancellationToken)
    {
        var reference = files.Repository("backend", "tools", "Meezan.Seed", "Data", "reference.json");
        await SeedExpenseCategoriesAsync(reference, cancellationToken);
        await SeedFundCategoriesAsync(reference, cancellationToken);
        await SeedSectorsAsync(reference, cancellationToken);
        await SeedLegalAsync(reference, cancellationToken);
        await SeedAssumptionsAsync(cancellationToken);
        await SeedGoldAsync(cancellationToken);
        if (!await sql.Roles.AnyAsync(x => x.Name == AdminRole, cancellationToken)) sql.Roles.Add(new IdentityRole(AdminRole) { NormalizedName = AdminRole.ToUpperInvariant() });
        await sql.SaveChangesAsync(cancellationToken);
    }

    private async Task SeedExpenseCategoriesAsync(JsonElement reference, CancellationToken cancellationToken)
    {
        var known = await sql.ExpenseCategories.ToDictionaryAsync(x => x.Slug, cancellationToken);
        short order = 0;
        foreach (var group in reference.Items("expenseCategories"))
        {
            var parent = Fill(Find(group), group, null, group.Items("items").All(x => x.Flag("essential") == true));
            await sql.SaveChangesAsync(cancellationToken);
            foreach (var item in group.Items("items")) Fill(Find(item), item, parent.Id, item.Flag("essential") == true);
        }

        await sql.SaveChangesAsync(cancellationToken);
        log.Count("expense categories", known.Count);

        ExpenseCategory Find(JsonElement item)
        {
            var slug = item.RequiredText("slug");
            if (known.TryGetValue(slug, out var category)) return category;
            category = new ExpenseCategory { Slug = slug, NameAr = "", NameEn = "" };
            sql.Add(category);
            return known[slug] = category;
        }

        ExpenseCategory Fill(ExpenseCategory category, JsonElement item, int? parentId, bool isEssential)
        {
            (category.NameAr, category.NameEn, category.ParentId) = (item.RequiredText("ar"), item.RequiredText("en"), parentId);
            (category.IsEssential, category.SortOrder) = (isEssential, ++order);
            category.Keywords = [.. item.Items("keywords").Select(x => x.GetString()!)];
            (category.UsualRank, category.UsualAmount) = ((byte?)item.Number("usualRank"), item.Number("usualAmount"));
            return category;
        }
    }

    private async Task SeedFundCategoriesAsync(JsonElement reference, CancellationToken cancellationToken)
    {
        var known = await sql.FundCategories.ToDictionaryAsync(x => x.Slug, cancellationToken);
        short order = 0;
        await AddLevelAsync(reference.Items("fundCategories"), null);
        log.Count("fund categories", known.Count);

        async Task AddLevelAsync(IEnumerable<JsonElement> level, int? parentId)
        {
            foreach (var item in level.ToList())
            {
                var slug = item.RequiredText("slug");
                if (!known.TryGetValue(slug, out var category))
                {
                    category = known[slug] = new FundCategory { Slug = slug, NameAr = "", NameEn = "" };
                    sql.Add(category);
                }

                (category.NameAr, category.NameEn, category.ParentId) = (item.RequiredText("ar"), item.RequiredText("en"), parentId);
                (category.NoteAr, category.NoteEn, category.SortOrder) = (item.Text("noteAr"), item.Text("noteEn"), ++order);
                await sql.SaveChangesAsync(cancellationToken);
                await AddLevelAsync(item.Items("children"), category.Id);
            }
        }
    }

    private async Task SeedSectorsAsync(JsonElement reference, CancellationToken cancellationToken)
    {
        var known = await sql.Sectors.ToDictionaryAsync(x => x.Slug, cancellationToken);
        foreach (var item in reference.Items("sectors"))
        {
            var slug = item.RequiredText("slug");
            if (!known.TryGetValue(slug, out var sector))
            {
                sector = known[slug] = new Sector { Slug = slug, NameAr = "", NameEn = "", Icon = "" };
                sql.Add(sector);
            }

            (sector.NameAr, sector.NameEn, sector.Icon) = (item.RequiredText("ar"), item.RequiredText("en"), item.RequiredText("icon"));
            sector.IsFinancial = item.Flag("financial") == true;
        }

        await sql.SaveChangesAsync(cancellationToken);
        log.Count("sectors", known.Count);
    }

    private async Task SeedLegalAsync(JsonElement reference, CancellationToken cancellationToken)
    {
        foreach (var item in reference.Items("legal"))
        {
            var (kind, version) = (Enum.Parse<LegalKind>(item.RequiredText("kind"), ignoreCase: true), (int)item.Number("version")!);
            if (await sql.LegalDocuments.AnyAsync(x => x.Kind == kind && x.Version == version, cancellationToken)) continue;
            sql.Add(new LegalDocument
            {
                Kind = kind, Version = version, IsDraft = true, PublishedAt = now,
                SectionsAr = JsonSerializer.Serialize(item.GetProperty("ar"), ReadableJson), SectionsEn = JsonSerializer.Serialize(item.GetProperty("en"), ReadableJson)
            });
        }

        await sql.SaveChangesAsync(cancellationToken);
        log.Count("legal documents", await sql.LegalDocuments.CountAsync(cancellationToken));
    }

    private static readonly JsonSerializerOptions ReadableJson = new() { Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping };

    private async Task SeedAssumptionsAsync(CancellationToken cancellationToken)
    {
        var settings = files.Market("set.json");
        foreach (var (setting, key) in FromSettings)
        {
            await SetAsync(key, decimal.Parse(settings.RequiredText(setting), System.Globalization.CultureInfo.InvariantCulture), $"meezaan.runasp.net settings, {setting}");
        }

        await SetAsync(AssumptionKeys.ReturnPrefix + "balanced", 25, "App prototype; the live settings have no value for it");
        await sql.SaveChangesAsync(cancellationToken);
        log.Count("assumptions", await sql.Assumptions.CountAsync(cancellationToken));

        async Task SetAsync(string key, decimal value, string source)
        {
            // What the admin changed later stays.
            if (await sql.Assumptions.AnyAsync(x => x.Key == key, cancellationToken)) return;
            sql.Add(new Assumption { Key = key, Value = value, AsOf = SampleDay, Source = source, UpdatedAt = now });
        }
    }

    private static readonly DateOnly SampleDay = new(2026, 12, 23);

    private async Task SeedGoldAsync(CancellationToken cancellationToken)
    {
        foreach (var (karat, price) in new[] { ((byte)21, 5600m), ((byte)24, 6400m) })
        {
            if (await sql.GoldQuotes.AnyAsync(x => x.Karat == karat, cancellationToken)) continue;
            sql.Add(new GoldQuote { Karat = karat, PricePerGram = price, PricedOn = SampleDay, Source = "Masrawy", UpdatedAt = now });
        }

        await sql.SaveChangesAsync(cancellationToken);
        log.Count("gold quotes", await sql.GoldQuotes.CountAsync(cancellationToken));
    }
}
