using MediatR;
using Meezan.Application.Common.Models.Response;
using Meezan.Application.V1.Contracts.Market;

namespace Meezan.Application.V1.Market.Queries.GetFund;

public sealed record GetFundQuery(string Code) : IRequest<ApiResponse<FundDetailDto>>;
