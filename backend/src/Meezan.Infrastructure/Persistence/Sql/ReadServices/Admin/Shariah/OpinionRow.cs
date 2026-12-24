using Meezan.Application.Features.Shariah.Queries.GetAdminShariah;
using Meezan.Domain.Enums.Shariah;

namespace Meezan.Infrastructure.Persistence.Sql.ReadServices.Admin.Shariah;

internal sealed class OpinionRow
{
    public string Source { get; init; } = string.Empty;
    public string State { get; init; } = string.Empty;
    public decimal? Percentage { get; init; }
    public string? Note { get; init; }
    public DateOnly? SourceUpdatedOn { get; init; }
    public DateTime FetchedAt { get; init; }

    public AdminOpinionDto ToDto() => new(Source, WireText.Parse<OpinionState>(State), Percentage, Note, SourceUpdatedOn, WireText.Utc(FetchedAt));
}
