namespace Meezan.Application.V1.Admin.Funds.ReadServices;

public sealed record AdminFundFilter(string? Q, string? Category, string? Manager, bool? Shariah, bool? Active, bool? NeedsReview, int Page, int PageSize);
