using MediatR;
using Meezan.Application.Common.Interfaces.Caching;
using Meezan.Application.Common.Interfaces.Persistence;
using Meezan.Application.Common.Interfaces.Queries.Learning;
using Meezan.Application.Common.Interfaces.Repositories.Learning;
using Meezan.Application.Common.Models.Response;

namespace Meezan.Application.Features.Learning.Commands.UpdateLesson;

public sealed class UpdateLessonCommandHandler
    : IRequestHandler<UpdateLessonCommand, ApiResponse<LearningLessonDto>>
{
    private const string PublishedCacheKey = "v1:learn:published";

    private readonly ILearningLessonRepository _repo;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMarketCacheService _cache;

    public UpdateLessonCommandHandler(
        ILearningLessonRepository repo,
        IUnitOfWork unitOfWork,
        IMarketCacheService cache)
    {
        _repo = repo;
        _unitOfWork = unitOfWork;
        _cache = cache;
    }

    public async Task<ApiResponse<LearningLessonDto>> Handle(
        UpdateLessonCommand request,
        CancellationToken cancellationToken)
    {
        var lesson = await _repo.GetByIdAsync(request.Id, cancellationToken);
        if (lesson is null)
            return ApiResponse<LearningLessonDto>.Failure("Lesson not found.");

        lesson.Slug = request.Slug.Trim().ToLowerInvariant();
        lesson.TrackKey = request.TrackKey.Trim();
        lesson.TrackTitleAr = request.TrackTitleAr.Trim();
        lesson.TrackOrder = request.TrackOrder;
        lesson.LessonOrder = request.LessonOrder;
        lesson.TitleAr = request.TitleAr.Trim();
        lesson.SummaryAr = request.SummaryAr.Trim();
        lesson.ContentMarkdown = request.ContentMarkdown;
        lesson.VisualKey = request.VisualKey;
        lesson.QuizJson = request.QuizJson;
        lesson.ActionRoute = request.ActionRoute;
        lesson.ActionLabelAr = request.ActionLabelAr;
        lesson.IsPublished = request.IsPublished;
        lesson.UpdatedAtUtc = DateTime.UtcNow;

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
