namespace Meezan.Domain.Entities.Users;

public sealed class LessonProgress
{
    public required string UserId { get; init; }
    public required string LessonSlug { get; init; }
    public DateTime CompletedAt { get; set; }
    public byte? QuizScorePct { get; set; }
}
