using Meezan.Domain.Enums.Shariah;

namespace Meezan.Domain.Entities.Shariah;

public sealed class ShariahOpinion
{
    public int Id { get; set; }
    public int StockId { get; set; }
    public required string Source { get; set; }
    public OpinionState State { get; set; }
    public decimal? Percentage { get; set; }
    public string? Note { get; set; }
    public string? DocumentUrl { get; set; }
    public DateOnly? SourceUpdatedOn { get; set; }
    public DateTime FetchedAt { get; set; }
}
