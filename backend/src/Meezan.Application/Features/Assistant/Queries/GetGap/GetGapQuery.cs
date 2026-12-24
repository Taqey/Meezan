using MediatR;
using Meezan.Application.Common.Models;

namespace Meezan.Application.Features.Assistant.Queries.GetGap;

/// <summary>How much fixed spending is above the usual income.</summary>
public sealed record GetGapQuery : IRequest<ApiResponse<GapDto>>;
