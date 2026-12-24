using MediatR;
using Meezan.Application.Common.Models.Response;
using Meezan.Application.V1.Contracts.Admin;

namespace Meezan.Application.V1.Admin.Shariah.Commands.RecomputeVerdicts;

/// <summary>After the rule or a standard changes.</summary>
public sealed record RecomputeVerdictsCommand : IRequest<ApiResponse<RecomputeDto>>;
