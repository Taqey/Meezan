namespace Meezan.Domain.Entities.Money;

/// <summary>Two levels: a group and its items. Expenses are recorded on items.</summary>
public sealed class ExpenseCategory
{
    public int Id { get; set; }
    public int? ParentId { get; set; }
    public required string Slug { get; set; }
    public required string NameAr { get; set; }
    public required string NameEn { get; set; }
    public bool IsEssential { get; set; }

    /// <summary>Other words people type for it, Arabic and English.</summary>
    public List<string> Keywords { get; set; } = [];
    public short SortOrder { get; set; }

    /// <summary>Shown as a usual item, with this amount, until the user has a history.</summary>
    public byte? UsualRank { get; set; }
    public decimal? UsualAmount { get; set; }
    public bool IsActive { get; set; } = true;
}
