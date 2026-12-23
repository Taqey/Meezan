using MediatR;
using Meezan.Application.Common.Models.Response;
using Meezan.Application.V1.Contracts.Market;

namespace Meezan.Application.V1.Assistant.Queries.GetDecisions;

public sealed record GetDecisionsQuery : IRequest<ApiResponse<IReadOnlyList<SavedDecisionDto>>>;
