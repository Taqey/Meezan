using MediatR;
using Meezan.Application.Common.Models.Response;
using Meezan.Application.Features.Funds.Listing.Dtos;

namespace Meezan.Application.Features.Funds.Listing.Queries.GetFundStats;

public sealed record GetFundStatsQuery : IRequest<ApiResponse<FundStatsDto>>;
