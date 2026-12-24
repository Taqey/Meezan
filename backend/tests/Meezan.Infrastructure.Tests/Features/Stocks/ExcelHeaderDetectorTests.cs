using Meezan.Infrastructure.DataSources.Indices.MemberFiles;

namespace Meezan.Infrastructure.Tests.Features.Stocks;

public class ExcelHeaderDetectorTests
{
    [Fact]
    public void HasConstituentHeaders_DetectsEnglishAndArabicHeaders()
    {
        Assert.True(ExcelHeaderDetector.HasConstituentHeaders(new Dictionary<string, int> { ["SYMBOL_CODE"] = 1 }));
        Assert.True(ExcelHeaderDetector.HasConstituentHeaders(new Dictionary<string, int> { ["الترقيم الدولي"] = 1 }));
        Assert.True(ExcelHeaderDetector.HasConstituentHeaders(new Dictionary<string, int> { ["اسم الشركة"] = 2 }));
        Assert.True(ExcelHeaderDetector.HasConstituentHeaders(new Dictionary<string, int> { ["Reuters Code"] = 3 }));
        Assert.False(ExcelHeaderDetector.HasConstituentHeaders(new Dictionary<string, int> { ["Price"] = 1, ["Date"] = 2 }));
    }

    [Fact]
    public void FindColumn_MatchesExactOrSubstringCaseInsensitively()
    {
        var map = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase)
        {
            ["Company Name (EGX)"] = 3,
            ["SECTOR_ARB"] = 5
        };

        Assert.Equal(3, ExcelHeaderDetector.FindColumn(map, "SYMB_NAME_ENG", "Company Name"));
        Assert.Equal(5, ExcelHeaderDetector.FindColumn(map, "SECTOR_ARB"));
        Assert.Equal(-1, ExcelHeaderDetector.FindColumn(map, "NON_EXISTENT"));
    }

    [Fact]
    public void FindWeightColumn_ExtractsColumnIndexAndEffectiveDate()
    {
        var map = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase)
        {
            ["SYMBOL"] = 1,
            ["Weight 15/12/2026"] = 4
        };

        var col = ExcelHeaderDetector.FindWeightColumn(map, out var effectiveDate);

        Assert.Equal(4, col);
        Assert.Equal(new DateTime(2026, 12, 15), effectiveDate);
    }

    [Fact]
    public void FindWeightColumn_MatchesArabicWeightWithoutDate()
    {
        var map = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase)
        {
            ["الوزن النسبي"] = 6
        };

        var col = ExcelHeaderDetector.FindWeightColumn(map, out var effectiveDate);

        Assert.Equal(6, col);
        Assert.Null(effectiveDate);
    }
}
