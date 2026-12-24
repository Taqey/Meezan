using MediatR;
using Meezan.Application.Common.Models;

namespace Meezan.Application.Features.Stocks.Queries.GetSectorMedians;

public sealed record GetSectorMediansQuery(string Ticker) : IRequest<ApiResponse<SectorMediansDto>>;
