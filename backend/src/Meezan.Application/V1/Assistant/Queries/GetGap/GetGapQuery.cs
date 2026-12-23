using MediatR;
using Meezan.Application.Common.Models.Response;
using Meezan.Application.V1.Contracts.Assistant;

namespace Meezan.Application.V1.Assistant.Queries.GetGap;

/// <summary>How much fixed spending is above the usual income.</summary>
public sealed record GetGapQuery : IRequest<ApiResponse<GapDto>>;
