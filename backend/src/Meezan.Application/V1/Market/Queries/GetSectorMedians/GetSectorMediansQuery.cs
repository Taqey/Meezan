using MediatR;
using Meezan.Application.Common.Models.Response;
using Meezan.Application.V1.Contracts.Market;

namespace Meezan.Application.V1.Market.Queries.GetSectorMedians;

public sealed record GetSectorMediansQuery(string Ticker) : IRequest<ApiResponse<SectorMediansDto>>;
