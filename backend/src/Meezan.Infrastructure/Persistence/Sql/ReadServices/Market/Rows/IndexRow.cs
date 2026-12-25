using Meezan.Application.Features.Indices.Common.Dtos;
using Meezan.Application.Features.Indices.Common.Helpers;
using Meezan.Application.Features.Market.Common.Dtos;

namespace Meezan.Infrastructure.Persistence.Sql.ReadServices.Market.Rows;

internal sealed class IndexRow
{
    public string Code { get; init; } = string.Empty;
    public string Name { get; init; } = string.Empty;
    public decimal? Value { get; init; }
    public decimal? ChangePct { get; init; }
    public DateTime? AsOf { get; init; }
    public int Stocks { get; init; }

    public IndexRowDto ToDto(DateTime? newest, DateOnly today, IReadOnlyList<ChartRange> ranges) => new(Code, Name, Stocks, ranges, Value, IndexFreshness.ChangeOf(ChangePct, AsOf, newest, today));
}
