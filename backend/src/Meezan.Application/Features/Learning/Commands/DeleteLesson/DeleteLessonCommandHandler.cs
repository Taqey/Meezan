using MediatR;
using Meezan.Application.Common.Interfaces.Caching;
using Meezan.Application.Common.Interfaces.Persistence;
using Meezan.Application.Common.Interfaces.Repositories.Learning;
using Meezan.Application.Common.Models.Response;

namespace Meezan.Application.Features.Learning.Commands.DeleteLesson;

public sealed class DeleteLessonCommandHandler : IRequestHandler<DeleteLessonCommand, ApiResponse>
{
    private const string PublishedCacheKey = "v1:learn:published";

    private readonly ILearningLessonRepository _repo;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMarketCacheService _cache;

    public DeleteLessonCommandHandler(
        ILearningLessonRepository repo,
        IUnitOfWork unitOfWork,
        IMarketCacheService cache)
    {
        _repo = repo;
        _unitOfWork = unitOfWork;
        _cache = cache;
    }

    public async Task<ApiResponse> Handle(
        DeleteLessonCommand request,
        CancellationToken cancellationToken)
    {
        var lesson = await _repo.GetByIdAsync(request.Id, cancellationToken);
        if (lesson is null)
            return ApiResponse.Failure("Lesson not found.");

        _repo.Remove(lesson);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        await _cache.RemoveAsync(PublishedCacheKey, cancellationToken);
        return ApiResponse.Success("Lesson deleted.");
    }
}
