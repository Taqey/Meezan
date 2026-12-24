namespace Meezan.Domain.Entities.Stocks;

public sealed class Sector
{
    public int Id { get; set; }
    public required string Slug { get; set; }
    public required string NameAr { get; set; }
    public required string NameEn { get; set; }
    public required string Icon { get; set; }

    /// <summary>Banks and financial services: some ratios do not apply to them.</summary>
    public bool IsFinancial { get; set; }
}
