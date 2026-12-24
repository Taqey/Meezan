using MediatR;
using Meezan.Application.Common.Models.Response;

namespace Meezan.Application.V1.Admin.Academy.Commands.DeleteLesson;

/// <summary>Deleting a lesson that is already gone is also a success.</summary>
public sealed record DeleteLessonCommand(string Slug) : IRequest<ApiResponse>;
