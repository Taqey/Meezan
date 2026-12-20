using MediatR;
using Meezan.Application.Common.Models.Response;

namespace Meezan.Application.Features.Shariah.Commands.RecomputeVerdicts;

public record RecomputeVerdictsCommand : IRequest<ApiResponse<RecomputeVerdictsResult>>;
