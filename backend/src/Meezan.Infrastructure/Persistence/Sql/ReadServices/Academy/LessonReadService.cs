using Meezan.Application.Common.Interfaces.Caching;
using Meezan.Application.Common.Interfaces.ReadServices;
using Meezan.Application.Common.Models;
using Meezan.Application.Features.Lessons.Common.Dtos;
using Meezan.Application.Features.Lessons.Queries.GetAdminLessons;
using Meezan.Application.Features.Lessons.Queries.GetLesson;
using Meezan.Application.Features.Lessons.Queries.GetLessons;
using Meezan.Infrastructure.Persistence.Mongo;
using Meezan.Infrastructure.Persistence.Mongo.Documents;
using Meezan.Infrastructure.Persistence.Sql.ReadServices.Common;
using MongoDB.Driver;

namespace Meezan.Infrastructure.Persistence.Sql.ReadServices.Academy;

/// <summary>A lesson without English shows its Arabic.</summary>
internal sealed class LessonReadService(MeezanMongoContext mongo, IAppCache cache) : ILessonReadService
{
    private static readonly SortDefinition<LessonDocument> InOrder = Builders<LessonDocument>.Sort.Ascending(l => l.TrackOrder).Ascending(l => l.SortOrder).Ascending(l => l.Id);

    private static bool IsEnglish => ReadSql.Language == "en";

    public async Task<PageDto<LessonRowDto>> GetPublishedAsync(int page, int pageSize, CancellationToken cancellationToken = default)
    {
        var isEnglish = IsEnglish;
        return await cache.GetOrCreateAsync($"lessons:{ReadSql.Language}:{page}:{pageSize}", CachePolicy.Reference, [CacheTags.Lessons], async token =>
        {
            var total = (int)await mongo.Lessons.CountDocumentsAsync(l => l.IsPublished, cancellationToken: token);
            var rows = await mongo.Lessons.Find(l => l.IsPublished).Sort(InOrder).Skip((page - 1) * pageSize).Limit(pageSize)
                .Project(l => new { l.Id, l.Track, l.TrackOrder, l.SortOrder, l.TitleAr, l.TitleEn, l.TrackTitleAr, l.SummaryAr }).ToListAsync(token);
            return new PageDto<LessonRowDto>([.. rows.Select(l => new LessonRowDto(l.Id, l.Track, l.TrackOrder, l.SortOrder, isEnglish ? l.TitleEn ?? l.TitleAr : l.TitleAr, l.TrackTitleAr, l.SummaryAr))], page, pageSize, total);
        }, cancellationToken);
    }

    public async Task<LessonDto?> GetPublishedAsync(string slug, CancellationToken cancellationToken = default)
    {
        var isEnglish = IsEnglish;
        return await cache.GetOrCreateAsync<LessonDto?>($"lesson:{ReadSql.Language}:{slug}", CachePolicy.Reference, [CacheTags.Lessons], async token =>
            await mongo.Lessons.Find(l => l.Id == slug && l.IsPublished).FirstOrDefaultAsync(token) is { } l
                ? new(l.Id, l.Track, isEnglish ? l.TitleEn ?? l.TitleAr : l.TitleAr, isEnglish ? l.BodyEn ?? l.BodyAr : l.BodyAr, [.. l.Quiz.Select(q => ToDto(q, isEnglish))], l.TrackTitleAr, l.SummaryAr, l.VisualKey, l.ActionRoute, l.ActionLabelAr)
                : null, cancellationToken);
    }

    public async Task<PageDto<AdminLessonRowDto>> GetAllAsync(int page, int pageSize, CancellationToken cancellationToken = default)
    {
        var total = (int)await mongo.Lessons.CountDocumentsAsync(FilterDefinition<LessonDocument>.Empty, cancellationToken: cancellationToken);
        var rows = await mongo.Lessons.Find(FilterDefinition<LessonDocument>.Empty).Sort(InOrder).Skip((page - 1) * pageSize).Limit(pageSize)
            .Project(l => new AdminLessonRowDto(l.Id, l.Track, l.TrackOrder, l.SortOrder, l.TitleAr, l.IsPublished, l.Quiz.Count, l.UpdatedAt)).ToListAsync(cancellationToken);
        return new(rows, page, pageSize, total);
    }

    public async Task<LessonBody?> GetForEditingAsync(string slug, CancellationToken cancellationToken = default) =>
        await mongo.Lessons.Find(l => l.Id == slug).FirstOrDefaultAsync(cancellationToken) is { } l
            ? new(l.Track, l.TrackOrder, l.SortOrder, l.TitleAr, l.BodyAr, l.IsPublished, [.. l.Quiz.Select(q => new LessonQuestionBody(q.TextAr, q.OptionsAr, q.CorrectOption, q.TextEn, q.OptionsEn))],
                l.TrackTitleAr, l.TitleEn, l.SummaryAr, l.BodyEn, l.VisualKey, l.ActionRoute, l.ActionLabelAr)
            : null;

    private static LessonQuestionDto ToDto(LessonQuestion question, bool isEnglish) =>
        isEnglish && question.TextEn is not null && question.OptionsEn.Count == question.OptionsAr.Count ? new(question.TextEn, question.OptionsEn, question.CorrectOption) : new(question.TextAr, question.OptionsAr, question.CorrectOption);
}
