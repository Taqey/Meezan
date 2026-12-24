using MediatR;
using Meezan.Application.Common.Models;
using Meezan.Application.Features.Lessons.Common.Dtos;

namespace Meezan.Application.Features.Lessons.Commands.SaveLesson;

/// <summary>Writes a new lesson, or replaces the one with this slug.</summary>
public sealed record SaveLessonCommand(string Slug, LessonBody Body) : IRequest<ApiResponse>;
