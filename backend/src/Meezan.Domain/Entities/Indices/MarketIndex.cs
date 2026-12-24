namespace Meezan.Domain.Entities.Indices;

public sealed class MarketIndex
{
    public int Id { get; set; }
    public required string Code { get; set; }
    public required string OfficialNameAr { get; set; }
    public required string NameAr { get; set; }
    public required string NameEn { get; set; }
    public decimal? Value { get; set; }
    public decimal? ChangePct { get; set; }
    public DateTime? AsOf { get; set; }
    public string? Source { get; set; }
    public List<IndexConstituent> Constituents { get; } = [];
}
