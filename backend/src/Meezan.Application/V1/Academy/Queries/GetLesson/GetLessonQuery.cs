using MediatR;
using Meezan.Application.Common.Models.Response;
using Meezan.Application.V1.Contracts.Academy;

namespace Meezan.Application.V1.Academy.Queries.GetLesson;

public sealed record GetLessonQuery(string Slug) : IRequest<ApiResponse<LessonDto>>;
