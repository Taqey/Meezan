using MediatR;
using Meezan.Application.Common.Models;

namespace Meezan.Application.Features.Assistant.Queries.GetDecisions;

public sealed record GetDecisionsQuery : IRequest<ApiResponse<IReadOnlyList<SavedDecisionDto>>>;
