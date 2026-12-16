using Meezan.Application.Common.Interfaces.Caching;
using Meezan.Application.Common.Interfaces.Persistence;
using Meezan.Application.Common.Interfaces.Queries.Learning;
using Meezan.Application.Common.Interfaces.Repositories.Learning;
using Meezan.Domain.Entities;
using Meezan.WebApi.Extensions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OutputCaching;

namespace Meezan.WebApi.Controllers.Public;

[ApiController]
public class LearningController : ControllerBase
{
    private const string PublishedCacheKey = "v1:learn:published";
    private readonly ILearningReadQuery _readQuery;
    private readonly ILearningLessonRepository _repo;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMarketCacheService _cache;

    public LearningController(
        ILearningReadQuery readQuery,
        ILearningLessonRepository repo,
        IUnitOfWork unitOfWork,
        IMarketCacheService cache)
    {
        _readQuery = readQuery;
        _repo = repo;
        _unitOfWork = unitOfWork;
        _cache = cache;
    }

    public sealed record UpsertLessonRequest(
        string Slug,
        string TrackKey,
        string TrackTitleAr,
        int TrackOrder,
        int LessonOrder,
        string TitleAr,
        string SummaryAr,
        string ContentMarkdown,
        string? VisualKey,
        string? QuizJson,
        string? ActionRoute,
        string? ActionLabelAr,
        bool IsPublished = true);

    [HttpGet("api/public/learn")]
    [OutputCache(PolicyName = WebApiPerformanceExtensions.MarketRead300Policy)]
    public async Task<IActionResult> GetPublished(CancellationToken ct)
        => Ok(await _readQuery.GetPublishedAsync(ct));

    [HttpGet("api/public/learn/{slug}")]
    [OutputCache(PolicyName = WebApiPerformanceExtensions.MarketRead300Policy)]
    public async Task<IActionResult> GetBySlug(string slug, CancellationToken ct)
    {
        var item = await _readQuery.GetPublishedBySlugAsync(slug, ct);
        return item is null ? NotFound() : Ok(item);
    }

    [Authorize(Roles = "Admin")]
    [HttpGet("api/admin/learn")]
    public async Task<IActionResult> AdminGetAll(CancellationToken ct)
        => Ok(await _readQuery.GetAllAdminAsync(ct));

    [Authorize(Roles = "Admin")]
    [HttpPost("api/admin/learn")]
    public async Task<IActionResult> Create([FromBody] UpsertLessonRequest req, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(req.Slug) || string.IsNullOrWhiteSpace(req.TitleAr))
            return BadRequest(new { message = "Slug و TitleAr مطلوبان." });

        var slug = req.Slug.Trim().ToLowerInvariant();
        if (await _repo.SlugExistsAsync(slug, ct))
            return Conflict(new { message = "هذا الـ Slug مستخدم بالفعل." });

        var lesson = new LearningLesson
        {
            Slug = slug,
            TrackKey = req.TrackKey.Trim(),
            TrackTitleAr = req.TrackTitleAr.Trim(),
            TrackOrder = req.TrackOrder,
            LessonOrder = req.LessonOrder,
            TitleAr = req.TitleAr.Trim(),
            SummaryAr = req.SummaryAr.Trim(),
            ContentMarkdown = req.ContentMarkdown,
            VisualKey = req.VisualKey,
            QuizJson = req.QuizJson,
            ActionRoute = req.ActionRoute,
            ActionLabelAr = req.ActionLabelAr,
            IsPublished = req.IsPublished,
            UpdatedAtUtc = DateTime.UtcNow
        };

        _repo.Add(lesson);
        await _unitOfWork.SaveChangesAsync(ct);
        await _cache.RemoveAsync(PublishedCacheKey, ct);
        return Ok(lesson);
    }

    [Authorize(Roles = "Admin")]
    [HttpPut("api/admin/learn/{id:int}")]
    public async Task<IActionResult> Update(int id, [FromBody] UpsertLessonRequest req, CancellationToken ct)
    {
        var lesson = await _repo.GetByIdAsync(id, ct);
        if (lesson is null) return NotFound();

        lesson.Slug = req.Slug.Trim().ToLowerInvariant();
        lesson.TrackKey = req.TrackKey.Trim();
        lesson.TrackTitleAr = req.TrackTitleAr.Trim();
        lesson.TrackOrder = req.TrackOrder;
        lesson.LessonOrder = req.LessonOrder;
        lesson.TitleAr = req.TitleAr.Trim();
        lesson.SummaryAr = req.SummaryAr.Trim();
        lesson.ContentMarkdown = req.ContentMarkdown;
        lesson.VisualKey = req.VisualKey;
        lesson.QuizJson = req.QuizJson;
        lesson.ActionRoute = req.ActionRoute;
        lesson.ActionLabelAr = req.ActionLabelAr;
        lesson.IsPublished = req.IsPublished;
        lesson.UpdatedAtUtc = DateTime.UtcNow;

        await _unitOfWork.SaveChangesAsync(ct);
        await _cache.RemoveAsync(PublishedCacheKey, ct);
        return Ok(lesson);
    }

    [Authorize(Roles = "Admin")]
    [HttpDelete("api/admin/learn/{id:int}")]
    public async Task<IActionResult> Delete(int id, CancellationToken ct)
    {
        var lesson = await _repo.GetByIdAsync(id, ct);
        if (lesson is null) return NotFound();

        _repo.Remove(lesson);
        await _unitOfWork.SaveChangesAsync(ct);
        await _cache.RemoveAsync(PublishedCacheKey, ct);
        return NoContent();
    }
}
