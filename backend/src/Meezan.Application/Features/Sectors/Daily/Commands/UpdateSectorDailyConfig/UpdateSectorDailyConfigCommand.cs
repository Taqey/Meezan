using MediatR;
using Meezan.Application.Common.Models.Response;
using Meezan.Application.Features.Sectors.Daily.Dtos;

namespace Meezan.Application.Features.Sectors.Daily.Commands.UpdateSectorDailyConfig;

public sealed record UpdateSectorDailyConfigCommand(
    decimal? UsdEgpRate,
    string? WeightingMethod,
    bool? ExternalSectorPullEnabled) : IRequest<ApiResponse<UpdateSectorDailyConfigResultDto>>;
