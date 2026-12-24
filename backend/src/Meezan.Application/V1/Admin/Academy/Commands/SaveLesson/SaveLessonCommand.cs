using MediatR;
using Meezan.Application.Common.Models.Response;
using Meezan.Application.V1.Contracts.Admin;

namespace Meezan.Application.V1.Admin.Academy.Commands.SaveLesson;

/// <summary>Writes a new lesson, or replaces the one with this slug.</summary>
public sealed record SaveLessonCommand(string Slug, LessonBody Body) : IRequest<ApiResponse>;
