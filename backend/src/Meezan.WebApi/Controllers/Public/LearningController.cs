using Meezan.Domain.Entities;
using Meezan.Infrastructure.Persistence;
using Meezan.WebApi.Extensions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OutputCaching;
using Microsoft.EntityFrameworkCore;

namespace Meezan.WebApi.Controllers.Public;

[ApiController]
public class LearningController : ControllerBase
{
    private readonly ApplicationDbContext _db;

    public LearningController(ApplicationDbContext db)
    {
        _db = db;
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
    {
        var items = await _db.LearningLessons
            .AsNoTracking()
            .Where(l => l.IsPublished)
            .OrderBy(l => l.TrackOrder)
            .ThenBy(l => l.LessonOrder)
            .ToListAsync(ct);

        return Ok(items);
    }

    [HttpGet("api/public/learn/{slug}")]
    [OutputCache(PolicyName = WebApiPerformanceExtensions.MarketRead300Policy)]
    public async Task<IActionResult> GetBySlug(string slug, CancellationToken ct)
    {
        var item = await _db.LearningLessons
            .AsNoTracking()
            .FirstOrDefaultAsync(l => l.Slug == slug && l.IsPublished, ct);

        return item is null ? NotFound() : Ok(item);
    }

    [Authorize(Roles = "Admin")]
    [HttpGet("api/admin/learn")]
    public async Task<IActionResult> AdminGetAll(CancellationToken ct)
    {
        var items = await _db.LearningLessons
            .AsNoTracking()
            .OrderBy(l => l.TrackOrder)
            .ThenBy(l => l.LessonOrder)
            .ToListAsync(ct);

        return Ok(items);
    }

    [Authorize(Roles = "Admin")]
    [HttpPost("api/admin/learn")]
    public async Task<IActionResult> Create([FromBody] UpsertLessonRequest req, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(req.Slug) || string.IsNullOrWhiteSpace(req.TitleAr))
            return BadRequest(new { message = "Slug و TitleAr مطلوبان." });

        var slug = req.Slug.Trim().ToLowerInvariant();
        if (await _db.LearningLessons.AnyAsync(l => l.Slug == slug, ct))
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

        _db.LearningLessons.Add(lesson);
        await _db.SaveChangesAsync(ct);
        return Ok(lesson);
    }

    [Authorize(Roles = "Admin")]
    [HttpPut("api/admin/learn/{id:int}")]
    public async Task<IActionResult> Update(int id, [FromBody] UpsertLessonRequest req, CancellationToken ct)
    {
        var lesson = await _db.LearningLessons.FirstOrDefaultAsync(l => l.Id == id, ct);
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

        await _db.SaveChangesAsync(ct);
        return Ok(lesson);
    }

    [Authorize(Roles = "Admin")]
    [HttpDelete("api/admin/learn/{id:int}")]
    public async Task<IActionResult> Delete(int id, CancellationToken ct)
    {
        var lesson = await _db.LearningLessons.FirstOrDefaultAsync(l => l.Id == id, ct);
        if (lesson is null) return NotFound();

        _db.LearningLessons.Remove(lesson);
        await _db.SaveChangesAsync(ct);
        return NoContent();
    }
}
