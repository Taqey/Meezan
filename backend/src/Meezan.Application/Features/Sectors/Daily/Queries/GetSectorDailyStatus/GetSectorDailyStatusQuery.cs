using MediatR;
using Meezan.Application.Common.Models.Response;
using Meezan.Application.Features.Sectors.Daily.Dtos;

namespace Meezan.Application.Features.Sectors.Daily.Queries.GetSectorDailyStatus;

public sealed record GetSectorDailyStatusQuery : IRequest<ApiResponse<SectorDailyStatusDto>>;
