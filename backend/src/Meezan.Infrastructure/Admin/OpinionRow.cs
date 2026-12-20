namespace Meezan.Infrastructure.Admin;

internal sealed class OpinionRow
{
    public int Id { get; set; }
    public int SourceKey { get; set; }
    public string? Status { get; set; }
    public decimal? Percentage { get; set; }
    public string? Note { get; set; }
    public DateTime? SourceLastUpdated { get; set; }
    public DateTime FetchedAt { get; set; }
}
