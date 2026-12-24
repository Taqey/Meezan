using Meezan.Infrastructure.OldSchema.Primitives;

namespace Meezan.Infrastructure.OldSchema.Entities.Learning;

public class LearningLesson : AggregateRoot<int>
{
    public string Slug { get; set; } = string.Empty;
    public string TrackKey { get; set; } = "basics";
    public string TrackTitleAr { get; set; } = string.Empty;
    public int TrackOrder { get; set; }
    public int LessonOrder { get; set; }
    public string TitleAr { get; set; } = string.Empty;
    public string SummaryAr { get; set; } = string.Empty;
    public string ContentMarkdown { get; set; } = string.Empty;
    /// <summary>Optional visual widget key: candlestick_atlas | support_resistance | price_channel | indicators | moving_averages | market_maker</summary>
    public string? VisualKey { get; set; }
    public string? QuizJson { get; set; }
    public string? ActionRoute { get; set; }
    public string? ActionLabelAr { get; set; }
    public bool IsPublished { get; set; } = true;
    public DateTime UpdatedAtUtc { get; set; } = DateTime.UtcNow;
}
