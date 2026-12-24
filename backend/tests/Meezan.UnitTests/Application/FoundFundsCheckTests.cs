using Meezan.Application.Common.Models;
using Meezan.Application.Features.DataSources.Common.Helpers;
using Meezan.Application.Features.DataSources.Common.Models;

namespace Meezan.UnitTests.Application;

public sealed class FoundFundsCheckTests
{
    private static readonly SourceFund Ours = Source(1, "B35", "صندوق بلتون بي 35 ( B35 )", "Beltone B35 Fund - EGX35 LV");
    private static readonly SourceFund New = Source(2, "B100", "صندوق بلتون بي 100", "Beltone B100 Fund");
    private static readonly SourceFund Same = Source(3, "BWX", "صندوق بلتون وفره لأسهم مؤشر الشريعه EGX33", "Beltone Wafra EGX33", isShariah: true);

    [Fact]
    public void Tells_new_from_probably_the_same_and_only_once()
    {
        var first = FoundFundsCheck.Run([Ours, New, Same], OurFunds.All, []);

        Assert.Equal(["B100", "BWX"], first.Reported);
        Assert.StartsWith("B100: new.", first.Notes[0]);
        Assert.StartsWith("BWX: probably the same as BWA,", first.Notes[1]);
        Assert.Equal([FoundFundState.Ours, FoundFundState.Reported, FoundFundState.Reported], first.ToRemember.Select(x => x.State));

        var second = FoundFundsCheck.Run([Ours, New, Same], OurFunds.All, first.ToRemember);
        Assert.Equal((0, 0, 0, 2), (second.Reported.Count, second.Notes.Count, second.ToRemember.Count, second.Waiting));
    }

    [Theory]
    [InlineData(FoundFundState.Same)]
    [InlineData(FoundFundState.Ignored)]
    public void What_an_admin_closed_stays_closed(FoundFundState state)
    {
        var report = FoundFundsCheck.Run([New], OurFunds.All, [FoundFundsCheck.ToFound(New, state, null)]);

        Assert.Equal((0, 0), (report.Reported.Count, report.Waiting));
    }

    [Fact]
    public void A_changed_code_is_recognised_by_the_number_of_the_source()
    {
        var remembered = FoundFundsCheck.Run([Ours], OurFunds.All, []).ToRemember;

        var report = FoundFundsCheck.Run([Ours with { Code = "BLT35", NameAr = "اسم تاني خالص", NameEn = null }], OurFunds.All, remembered);

        Assert.StartsWith("BLT35: probably the same as B35,", Assert.Single(report.Notes));
    }

    [Fact]
    public void Funds_of_other_countries_are_remembered_without_a_word()
    {
        var report = FoundFundsCheck.Run([Source(9, "SPWO", "صندوق SP للأسهم العالمية", "SP Funds World ETF", country: "US")], OurFunds.All, []);

        Assert.Equal((0, FoundFundState.Ignored), (report.Reported.Count, Assert.Single(report.ToRemember).State));
    }

    [Fact]
    public void A_fund_that_was_added_since_is_ours()
    {
        var remembered = FoundFundsCheck.Run([New], OurFunds.All, []).ToRemember;

        var report = FoundFundsCheck.Run([New], [.. OurFunds.All, FoundFundsCheck.ToIdentity(New)], remembered);

        Assert.Equal((0, FoundFundState.Ours), (report.Reported.Count, Assert.Single(report.ToRemember).State));
    }

    private static SourceFund Source(long id, string code, string nameAr, string nameEn, bool isShariah = false, string country = "EG") =>
        new(id, code, nameAr, nameEn, "equity", "EGP", isShariah, true, null, null, null, null, "BELTONE", null, null, null, null, 10, new(2026, 12, 23), code.ToLowerInvariant(), null, country);
}
