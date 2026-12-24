using Meezan.Application.V1.Contracts.Market;
using Meezan.Application.V1.Market.Helpers;

namespace Meezan.Infrastructure.ReadServicesV1.Market.Rows;

internal sealed class IndexRow
{
    public string Code { get; init; } = string.Empty;
    public string Name { get; init; } = string.Empty;
    public decimal? Value { get; init; }
    public decimal? ChangePct { get; init; }
    public DateTime? AsOf { get; init; }
    public int Stocks { get; init; }

    public IndexRowDto ToDto(DateTime? newest, DateOnly today) => new(Code, Name, Stocks, Value, IndexFreshness.ChangeOf(ChangePct, AsOf, newest, today));
}
