namespace Meezan.Infrastructure.Admin;

internal sealed class DataStatusRow
{
    public string Ticker { get; set; } = string.Empty;
    public string? NameAr { get; set; }
    public string? NameEn { get; set; }
    public int DataStatus { get; set; }
    public DateTime UpdatedAt { get; set; }
}
