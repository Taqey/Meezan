using MediatR;
using Meezan.Application.Common.Models;
using Meezan.Application.Features.Assistant.Common.Dtos;

namespace Meezan.Application.Features.Assistant.Queries.GetAssessment;

public sealed record GetAssessmentQuery : IRequest<ApiResponse<AssessmentDto>>;
