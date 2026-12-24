using Meezan.Domain.Services.Assistant;
using System.Text.Json;

namespace Meezan.UnitTests.Domain;

public sealed class AssistantCasesTests
{
    private const string File = "assistant";

    private static readonly Dictionary<string, Func<JsonElement, object?>> Rules = new()
    {
        ["investmentPlan"] = i => InvestmentPlan.Calculate(SharedCases.Read<InvestmentPlanInput>(i)),
        ["assistantPath"] = i => AssistantPath.Build(SharedCases.Read<AssistantPathInput>(i)),
        ["healthScore"] = i => HealthScore.Calculate(SharedCases.Read<HealthScoreInput>(i)),
    };

    public static TheoryData<string, string> Cases => SharedCases.Names(File);

    [Theory]
    [MemberData(nameof(Cases))]
    public void Matches_the_shared_case(string rule, string name) => SharedCases.Check(File, rule, name, Rules);

    [Fact]
    public void Covers_every_group() => Assert.Equal(SharedCases.Rules(File), Rules.Keys.Order());
}
