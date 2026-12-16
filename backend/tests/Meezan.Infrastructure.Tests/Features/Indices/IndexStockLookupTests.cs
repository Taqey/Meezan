using Meezan.Application.Features.Indices.Services;
using Meezan.Domain.Entities;

namespace Meezan.Infrastructure.Tests.Features.Indices;

public class IndexStockLookupTests
{
    [Fact]
    public void FindExistingByTicker_MatchesCaseInsensitively()
    {
        var comi = new Stock { Id = 1, Ticker = "COMI", NameAr = "البنك التجاري الدولي" };
        var lookup = new IndexStockLookup(new[] { comi });

        Assert.Same(comi, lookup.FindExistingByTicker("  comi "));
        Assert.Null(lookup.FindExistingByTicker("UNKNOWN"));
        Assert.Null(lookup.FindExistingByTicker("   "));
    }

    [Fact]
    public void TryResolveByArabicName_MatchesNormalizedVariants_AndFirstMatchWins()
    {
        var first = new Stock { Id = 1, Ticker = "FIRST", NameAr = "أبو قير للأسمدة" };
        var duplicate = new Stock { Id = 2, Ticker = "SECOND", NameAr = "ابو قير للاسمدة" };
        var lookup = new IndexStockLookup(new[] { first, duplicate });

        var found = lookup.TryResolveByArabicName("ابو قير للاسمدة ", out var inSession, out var dbTicker);

        Assert.True(found);
        Assert.Null(inSession);
        Assert.Equal("FIRST", dbTicker);
    }

    [Fact]
    public void RegisterNew_MakesStockDiscoverableInSession_ByArabicNameAndTicker()
    {
        var lookup = new IndexStockLookup(Array.Empty<Stock>());
        var created = new Stock { Ticker = "AR_TEST", NameAr = "إعمار مصر للتنمية" };

        lookup.RegisterNew(created);

        Assert.Same(created, lookup.FindExistingByTicker("ar_test"));
        Assert.True(lookup.TryResolveByArabicName("اعمار مصر للتنميه", out var inSession, out var dbTicker));
        Assert.Same(created, inSession);
        Assert.Null(dbTicker);
    }
}
