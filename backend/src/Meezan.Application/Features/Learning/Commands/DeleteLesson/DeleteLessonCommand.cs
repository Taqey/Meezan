using MediatR;
using Meezan.Application.Common.Models.Response;

namespace Meezan.Application.Features.Learning.Commands.DeleteLesson;

public sealed record DeleteLessonCommand(int Id) : IRequest<ApiResponse>;
