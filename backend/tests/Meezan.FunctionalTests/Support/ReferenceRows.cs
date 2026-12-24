using Meezan.Domain.Entities.Money;
using Meezan.Domain.Entities.Platform;
using Meezan.Domain.Enums.Platform;
using Meezan.Infrastructure.Persistence.Sql;

namespace Meezan.FunctionalTests.Support;

/// <summary>The few rows every test needs: two groups of categories and the legal texts.</summary>
public static class ReferenceRows
{
    public const string Sections = """[{"title":"One","body":"Text"}]""";

    public static int Groceries { get; private set; }
    public static int Rent { get; private set; }
    public static int Coffee { get; private set; }
    public static int Food { get; private set; }

    public static async Task AddAsync(MeezanDbContext context)
    {
        var published = new DateTime(2026, 12, 1, 0, 0, 0, DateTimeKind.Utc);
        context.LegalDocuments.AddRange(
            new LegalDocument { Kind = LegalKind.Terms, Version = 1, SectionsAr = Sections, SectionsEn = Sections, PublishedAt = published },
            new LegalDocument { Kind = LegalKind.Privacy, Version = 1, SectionsAr = Sections, SectionsEn = Sections, PublishedAt = published });

        var food = Category("food", "الأكل", "Food", true, 1);
        var home = Category("home", "البيت", "Home", true, 2);
        var outings = Category("outings", "الخروجات", "Outings", false, 3);
        context.ExpenseCategories.AddRange(food, home, outings);
        await context.SaveChangesAsync();

        var groceries = Category("groceries", "سوبر ماركت", "Groceries", true, 1, food.Id, rank: 1);
        var rent = Category("rent", "إيجار", "Rent", true, 2, home.Id);
        var coffee = Category("coffee", "قهوة", "Coffee", false, 3, outings.Id, rank: 2);
        coffee.Keywords = ["قهوة", "coffee", "كافيه"];
        context.ExpenseCategories.AddRange(groceries, rent, coffee);
        await context.SaveChangesAsync();
        (Food, Groceries, Rent, Coffee) = (food.Id, groceries.Id, rent.Id, coffee.Id);
    }

    private static ExpenseCategory Category(string slug, string ar, string en, bool isEssential, short order, int? parent = null, byte? rank = null) => new()
    {
        Slug = slug,
        NameAr = ar,
        NameEn = en,
        IsEssential = isEssential,
        SortOrder = order,
        ParentId = parent,
        UsualRank = rank,
        UsualAmount = rank is null ? null : 50,
    };
}
