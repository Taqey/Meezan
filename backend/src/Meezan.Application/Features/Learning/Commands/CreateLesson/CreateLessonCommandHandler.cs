using MediatR;
using Meezan.Application.Common.Interfaces.Caching;
using Meezan.Application.Common.Interfaces.Persistence;
using Meezan.Application.Common.Interfaces.Queries.Learning;
using Meezan.Application.Common.Interfaces.Repositories.Learning;
using Meezan.Application.Common.Models.Response;
using Meezan.Domain.Entities;

namespace Meezan.Application.Features.Learning.Commands.CreateLesson;

public sealed class CreateLessonCommandHandler
    : IRequestHandler<CreateLessonCommand, ApiResponse<LearningLessonDto>>
{
    private const string PublishedCacheKey = "v1:learn:published";

    private readonly ILearningLessonRepository _repo;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMarketCacheService _cache;

    public CreateLessonCommandHandler(
        ILearningLessonRepository repo,
        IUnitOfWork unitOfWork,
        IMarketCacheService cache)
    {
        _repo = repo;
        _unitOfWork = unitOfWork;
        _cache = cache;
    }

    public async Task<ApiResponse<LearningLessonDto>> Handle(
        CreateLessonCommand request,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.Slug) || string.IsNullOrWhiteSpace(request.TitleAr))
            return ApiResponse<LearningLessonDto>.Failure("Validation:Slug و TitleAr مطلوبان.");

        var slug = request.Slug.Trim().ToLowerInvariant();
        if (await _repo.SlugExistsAsync(slug, cancellationToken))
            return ApiResponse<LearningLessonDto>.Failure("Conflict:هذا الـ Slug مستخدم بالفعل.");

        var lesson = new LearningLesson
        {
            Slug = slug,
            TrackKey = request.TrackKey.Trim(),
            TrackTitleAr = request.TrackTitleAr.Trim(),
            TrackOrder = request.TrackOrder,
            LessonOrder = request.LessonOrder,
            TitleAr = request.TitleAr.Trim(),
            SummaryAr = request.SummaryAr.Trim(),
            ContentMarkdown = request.ContentMarkdown,
            VisualKey = request.VisualKey,
            QuizJson = request.QuizJson,
            ActionRoute = request.ActionRoute,
            ActionLabelAr = request.ActionLabelAr,
            IsPublished = request.IsPublished,
            UpdatedAtUtc = DateTime.UtcNow
        };

        _repo.Add(lesson);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        await _cache.RemoveAsync(PublishedCacheKey, cancellationToken);
        return ApiResponse<LearningLessonDto>.Success(new LearningLessonDto
        {
            Id = lesson.Id,
            Slug = lesson.Slug,
            TrackKey = lesson.TrackKey,
            TrackTitleAr = lesson.TrackTitleAr,
            TrackOrder = lesson.TrackOrder,
            LessonOrder = lesson.LessonOrder,
            TitleAr = lesson.TitleAr,
            SummaryAr = lesson.SummaryAr,
            ContentMarkdown = lesson.ContentMarkdown,
            VisualKey = lesson.VisualKey,
            QuizJson = lesson.QuizJson,
            ActionRoute = lesson.ActionRoute,
            ActionLabelAr = lesson.ActionLabelAr,
            IsPublished = lesson.IsPublished,
            UpdatedAtUtc = lesson.UpdatedAtUtc
        });
    }
}
