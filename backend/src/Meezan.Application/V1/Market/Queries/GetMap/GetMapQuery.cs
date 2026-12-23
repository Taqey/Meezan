using MediatR;
using Meezan.Application.Common.Models.Response;
using Meezan.Application.V1.Contracts.Market;

namespace Meezan.Application.V1.Market.Queries.GetMap;

public sealed record GetMapQuery(string Of) : IRequest<ApiResponse<IReadOnlyList<MapTileDto>>>;
