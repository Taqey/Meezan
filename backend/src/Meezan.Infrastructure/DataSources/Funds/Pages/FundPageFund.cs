namespace Meezan.Infrastructure.DataSources.Funds.Pages;

public sealed class FundPageFund
{
    public long Id { get; init; }
    public string? Name { get; init; }
    public string? NameEn { get; init; }
    public string? Code { get; init; }
    public string? Type { get; init; }
    public string? ManagementFee { get; init; }
    public string? MinimumInvestment { get; init; }
    public string? Aum { get; init; }
    public string? Currency { get; init; }
    public string? Country { get; init; }
    public bool? IsIslamic { get; init; }
    public bool? IsActive { get; init; }
    public string? RiskLevel { get; init; }
    public string? InceptionDate { get; init; }
    public string? Description { get; set; }
    public string? DescriptionEn { get; set; }
    public string? CurrentPrice { get; init; }

    /// <summary>The day the price is of. The fund's own updatedAt is the day the site changed something, and it moves without this one.</summary>
    public string? LastPriceUpdate { get; init; }
    public FundPageManager? AssetManager { get; init; }
}
