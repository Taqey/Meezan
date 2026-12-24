using Meezan.Domain.Enums.Assistant;

namespace Meezan.Infrastructure.Persistence.Sql.ReadServices.Assistant;

internal sealed class PlanRow
{
    public int BirthYear { get; init; }
    public string? Answers { get; init; }
    public decimal? MonthlyAmount { get; init; }
    public decimal? LumpSum { get; init; }
    public InvestmentWay? Way { get; init; }
}
