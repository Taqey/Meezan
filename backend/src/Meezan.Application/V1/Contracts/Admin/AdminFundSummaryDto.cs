namespace Meezan.Application.V1.Contracts.Admin;

public sealed record AdminFundSummaryDto(int Total, int Active, int Shariah, int ManualCategory, int NeedsReview, int WithoutPrice, DateOnly? LastPriceOn = null);
