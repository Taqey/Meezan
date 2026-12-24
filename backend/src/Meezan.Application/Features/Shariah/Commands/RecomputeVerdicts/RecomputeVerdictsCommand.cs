using MediatR;
using Meezan.Application.Common.Models;

namespace Meezan.Application.Features.Shariah.Commands.RecomputeVerdicts;

/// <summary>After the rule or a standard changes.</summary>
public sealed record RecomputeVerdictsCommand : IRequest<ApiResponse<RecomputeDto>>;
