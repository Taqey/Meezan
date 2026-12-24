namespace Meezan.Application.Features.Funds.Common.Models;

public sealed record AdminFundFilter(string? Q, string? Category, string? Manager, bool? Shariah, bool? Active, bool? NeedsReview, int Page, int PageSize);
