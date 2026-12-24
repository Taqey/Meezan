using MediatR;
using Meezan.Application.Common.Models;
using Meezan.Application.Features.Market.Common.Dtos;

namespace Meezan.Application.Features.Market.Queries.GetMap;

public sealed record GetMapQuery(string Of) : IRequest<ApiResponse<IReadOnlyList<MapTileDto>>>;
