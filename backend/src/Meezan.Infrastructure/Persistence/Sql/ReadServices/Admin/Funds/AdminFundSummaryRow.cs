using Meezan.Application.Features.Funds.Queries.GetFundSummary;

namespace Meezan.Infrastructure.Persistence.Sql.ReadServices.Admin.Funds;

internal sealed class AdminFundSummaryRow
{
    public int Total { get; init; }
    public int Active { get; init; }
    public int Shariah { get; init; }
    public int ManualCategory { get; init; }
    public int NeedsReview { get; init; }
    public int WithoutPrice { get; init; }
    public DateOnly? LastPriceOn { get; init; }

    public AdminFundSummaryDto ToDto() => new(Total, Active, Shariah, ManualCategory, NeedsReview, WithoutPrice, LastPriceOn);
}
