namespace Meezan.Application.Features.Funds.Queries.GetAdminFunds;

/// <param name="NeedsReview">It has no category, or sits on one that is split further.</param>
public sealed record AdminFundRowDto(string Code, string Name, string Manager, bool IsShariah, bool IsActive, bool IsManualCategory, bool NeedsReview, string? Category = null, decimal? Price = null, DateOnly? PriceOn = null);
