using Meezan.Infrastructure.Persistence.Mongo;
using Meezan.Infrastructure.Persistence.Mongo.Documents;
using Meezan.Migrate.Old;
using MongoDB.Driver;
using System.Text.Json;

namespace Meezan.Migrate.Moves;

internal sealed class LessonMove(MeezanMongoContext mongo, MoveReport report)
{
    private static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web);
    private readonly List<LessonDocument> _lessons = [];

    /// <summary>A lesson already in the new store stays as it is there.</summary>
    public async Task PlanAsync(OldDatabase old, CancellationToken cancellationToken)
    {
        var known = (await mongo.Lessons.Find(FilterDefinition<LessonDocument>.Empty).Project(x => x.Id).ToListAsync(cancellationToken)).ToHashSet();
        foreach (var lesson in old.Lessons.Where(x => !known.Contains(x.Slug)))
        {
            _lessons.Add(ToDocument(lesson));
            report.Count("lessons");
        }
    }

    public async Task WriteAsync(CancellationToken cancellationToken)
    {
        if (_lessons.Count == 0) return;
        await mongo.Lessons.BulkWriteAsync(_lessons.Select(x => new ReplaceOneModel<LessonDocument>(Builders<LessonDocument>.Filter.Eq(d => d.Id, x.Id), x) { IsUpsert = true }), cancellationToken: cancellationToken);
    }

    private LessonDocument ToDocument(OldLesson lesson) => new()
    {
        Id = lesson.Slug,
        Track = lesson.TrackKey,
        TrackTitleAr = lesson.TrackTitleAr,
        TrackOrder = lesson.TrackOrder,
        SortOrder = lesson.LessonOrder,
        TitleAr = lesson.TitleAr,
        SummaryAr = lesson.SummaryAr,
        BodyAr = lesson.ContentMarkdown,
        VisualKey = lesson.VisualKey,
        ActionRoute = lesson.ActionRoute,
        ActionLabelAr = lesson.ActionLabelAr,
        Quiz = ReadQuiz(lesson),
        IsPublished = lesson.IsPublished,
        UpdatedAt = lesson.UpdatedAtUtc
    };

    /// <summary>The old site kept one question, or a list of them.</summary>
    private List<LessonQuestion> ReadQuiz(OldLesson lesson)
    {
        if (string.IsNullOrWhiteSpace(lesson.QuizJson)) return [];
        try
        {
            var root = JsonSerializer.Deserialize<JsonElement>(lesson.QuizJson);
            var questions = root.ValueKind == JsonValueKind.Array ? root.Deserialize<List<OldQuestion>>(Json)! : [root.Deserialize<OldQuestion>(Json)!];
            return [.. questions.Where(x => x is { Question.Length: > 0, Options.Count: > 0 } && x.CorrectIndex >= 0 && x.CorrectIndex < x.Options.Count)
                .Select(x => new LessonQuestion { TextAr = x.Question, OptionsAr = [.. x.Options], CorrectOption = x.CorrectIndex })];
        }
        catch (JsonException)
        {
            report.Leave($"Lesson {lesson.Slug}: its quiz cannot be read, the lesson moves without it.");
            return [];
        }
    }
}
