using Meezan.Domain.Enums.Shariah;

namespace Meezan.Infrastructure.Persistence.Sql.ReadServices.Market.Rows;

internal sealed class OpinionRow
{
    public string Source { get; init; } = string.Empty;
    public OpinionState State { get; init; }
    public string? Note { get; init; }
}
