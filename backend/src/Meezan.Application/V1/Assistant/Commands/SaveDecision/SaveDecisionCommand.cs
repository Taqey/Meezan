using MediatR;
using Meezan.Application.Common.Models.Response;
using Meezan.Application.V1.Contracts.Common;
using Meezan.Application.V1.Contracts.Market;

namespace Meezan.Application.V1.Assistant.Commands.SaveDecision;

/// <summary>Only the numbers typed are kept; the result is always worked out again.</summary>
public sealed record SaveDecisionCommand(SaveDecisionBody Body) : IRequest<ApiResponse<IdDto>>;
