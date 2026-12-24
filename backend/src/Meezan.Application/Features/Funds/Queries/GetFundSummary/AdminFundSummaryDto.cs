namespace Meezan.Application.Features.Funds.Queries.GetFundSummary;

public sealed record AdminFundSummaryDto(int Total, int Active, int Shariah, int ManualCategory, int NeedsReview, int WithoutPrice, DateOnly? LastPriceOn = null);
