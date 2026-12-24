using MediatR;
using Meezan.Application.Common.Models;

namespace Meezan.Application.Features.Lessons.Commands.DeleteLesson;

/// <summary>Deleting a lesson that is already gone is also a success.</summary>
public sealed record DeleteLessonCommand(string Slug) : IRequest<ApiResponse>;
