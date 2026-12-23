namespace Meezan.Infrastructure.NoSqlV1.Documents;

public sealed class LessonQuestion
{
    public required string TextAr { get; init; }
    public string? TextEn { get; init; }
    public List<string> OptionsAr { get; init; } = [];
    public List<string> OptionsEn { get; init; } = [];
    public int CorrectOption { get; init; }
}
