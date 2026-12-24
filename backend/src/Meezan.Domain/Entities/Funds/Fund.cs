namespace Meezan.Domain.Entities.Funds;

public sealed class Fund
{
    public int Id { get; set; }
    public required string Code { get; set; }
    public required string OfficialNameAr { get; set; }
    public string? OfficialNameEn { get; set; }

    /// <summary>Approved short name. Null falls back to the official one in <see cref="NameAr"/>.</summary>
    public string? DisplayName { get; set; }
    public string? DisplayNameEn { get; set; }

    /// <summary>Computed by SQL Server: the name to show.</summary>
    public string NameAr { get; private set; } = string.Empty;
    public string NameEn { get; private set; } = string.Empty;

    public int AssetManagerId { get; set; }
    public AssetManager? AssetManager { get; set; }
    public string? Logo { get; set; }
    public string Currency { get; set; } = "EGP";
    public bool IsShariah { get; set; }
    public byte? RiskLevel { get; set; }

    /// <summary>Null when unknown, never zero for unknown.</summary>
    public decimal? ManagementFeePct { get; set; }
    public string? MinimumAr { get; set; }
    public string? MinimumEn { get; set; }
    public DateOnly? InceptionOn { get; set; }

    /// <summary>The index an equity fund follows or tries to beat.</summary>
    public int? TracksIndexId { get; set; }
    public bool IsActive { get; set; } = true;

    public FundPerformance? Performance { get; set; }
    public FundCategoryAssignment? Category { get; set; }
}
