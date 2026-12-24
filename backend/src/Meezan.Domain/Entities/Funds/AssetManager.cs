namespace Meezan.Domain.Entities.Funds;

public sealed class AssetManager
{
    public int Id { get; set; }
    public required string Code { get; set; }
    public required string NameAr { get; set; }
    public required string NameEn { get; set; }
    public string? Logo { get; set; }
}
