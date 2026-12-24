namespace Meezan.Domain.Entities.Funds;

/// <summary>The single fund tree. A fund sits on one node; parents count their descendants.</summary>
public sealed class FundCategory
{
    public int Id { get; set; }
    public int? ParentId { get; set; }
    public required string Slug { get; set; }
    public required string NameAr { get; set; }
    public required string NameEn { get; set; }
    public string? NoteAr { get; set; }
    public string? NoteEn { get; set; }
    public short SortOrder { get; set; }
}
