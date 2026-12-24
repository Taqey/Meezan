using MediatR;
using Meezan.Application.Common.Models;

namespace Meezan.Application.Features.Assistant.Commands.SaveDecision;

/// <summary>Only the numbers typed are kept; the result is always worked out again.</summary>
public sealed record SaveDecisionCommand(SaveDecisionBody Body) : IRequest<ApiResponse<IdDto>>;
