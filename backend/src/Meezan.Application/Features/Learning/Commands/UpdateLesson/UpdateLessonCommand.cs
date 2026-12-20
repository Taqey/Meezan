using MediatR;
using Meezan.Application.Common.Interfaces.Queries.Learning;
using Meezan.Application.Common.Models.Response;

namespace Meezan.Application.Features.Learning.Commands.UpdateLesson;

public sealed record UpdateLessonCommand(
    int Id,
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
    bool IsPublished) : IRequest<ApiResponse<LearningLessonDto>>;
