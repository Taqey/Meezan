using Meezan.Application.V1.Contracts.Market;

namespace Meezan.Infrastructure.ReadServicesV1.Market.Rows;

internal sealed class IndexRow
{
    public string Code { get; init; } = string.Empty;
    public string Name { get; init; } = string.Empty;
    public decimal? Value { get; init; }
    public decimal? ChangePct { get; init; }
    public int Stocks { get; init; }

    public IndexRowDto ToDto() => new(Code, Name, Stocks, Value, ChangePct);
}
