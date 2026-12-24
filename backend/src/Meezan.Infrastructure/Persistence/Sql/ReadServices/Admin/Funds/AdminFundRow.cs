using Meezan.Application.Features.Funds.Queries.GetAdminFunds;

namespace Meezan.Infrastructure.Persistence.Sql.ReadServices.Admin.Funds;

internal sealed class AdminFundRow
{
    public string Code { get; init; } = string.Empty;
    public string Name { get; init; } = string.Empty;
    public string Manager { get; init; } = string.Empty;
    public bool IsShariah { get; init; }
    public bool IsActive { get; init; }
    public bool IsManualCategory { get; init; }
    public bool NeedsReview { get; init; }
    public string? Category { get; init; }
    public decimal? Price { get; init; }
    public DateOnly? PriceOn { get; init; }

    public AdminFundRowDto ToDto() => new(Code, Name, Manager, IsShariah, IsActive, IsManualCategory, NeedsReview, Category, Price, PriceOn);
}
