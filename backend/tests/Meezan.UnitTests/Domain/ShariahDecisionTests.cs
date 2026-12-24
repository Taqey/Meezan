using Meezan.Domain.Enums.Shariah;
using Meezan.Domain.Services.Shariah;

namespace Meezan.UnitTests.Domain;

public sealed class ShariahDecisionTests
{
    [Fact]
    public void One_trusted_source_is_enough()
    {
        var decision = Decide([new("Musaffa", OpinionState.Compliant), new("Kashif", OpinionState.NonCompliant)], []);

        Assert.Equal(ShariahState.Compliant, decision.State);
        Assert.Equal(["Musaffa"], decision.DecidedBy);
    }

    [Fact]
    public void One_standard_is_enough()
    {
        var decision = Decide([], [new("aaoifi", OpinionState.NonCompliant), new("egx33", OpinionState.Compliant)]);

        Assert.Equal(ShariahState.Compliant, decision.State);
        Assert.Equal(["egx33"], decision.DecidedBy);
    }

    [Fact]
    public void Sources_are_named_before_standards() =>
        Assert.Equal(["Musaffa", "egx33"], Decide([new("Musaffa", OpinionState.Compliant)], [new("egx33", OpinionState.Compliant)]).DecidedBy);

    [Fact]
    public void A_prohibited_activity_overrides_everyone()
    {
        var decision = Decide([new("Musaffa", OpinionState.Compliant)], [new("egx33", OpinionState.Compliant)], activityOk: false);

        Assert.Equal(ShariahState.NonCompliant, decision.State);
        Assert.Empty(decision.DecidedBy);
    }

    [Fact]
    public void The_companys_own_board_settles_it()
    {
        var decision = ShariahDecision.Decide([new("Kashif", OpinionState.NonCompliant)], [new("egx33", OpinionState.NonCompliant)], activityOk: false, hasBoard: true);

        Assert.Equal(ShariahState.Compliant, decision.State);
        Assert.Equal(["board"], decision.DecidedBy);
        Assert.All(new[] { "ADIB", "SAUD", "FAIT", "FAITA", "ATLC", "AMIA" }, ticker => Assert.True(ShariahBoards.Has(ticker)));
        Assert.False(ShariahBoards.Has("COMI"));
    }

    [Fact]
    public void A_source_that_says_no_decides_when_nobody_says_yes() =>
        Assert.Equal(ShariahState.NonCompliant, Decide([new("Kashif", OpinionState.NonCompliant)], []).State);

    [Fact]
    public void Failing_the_standards_alone_is_unknown() =>
        Assert.Equal(ShariahState.Unknown, Decide([], [new("aaoifi", OpinionState.NonCompliant)]).State);

    [Fact]
    public void Mixed_opinions_are_unknown() => Assert.Equal(ShariahState.Unknown, Decide([new("Yaqeen", OpinionState.Mixed)], []).State);

    [Fact]
    public void No_data_is_unknown() => Assert.Equal(ShariahState.Unknown, Decide([], []).State);

    private static ShariahDecisionResult Decide(ShariahView[] sources, ShariahView[] standards, bool? activityOk = null) =>
        ShariahDecision.Decide(sources, standards, activityOk);
}
