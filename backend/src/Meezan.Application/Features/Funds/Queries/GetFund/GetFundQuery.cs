using MediatR;
using Meezan.Application.Common.Models;

namespace Meezan.Application.Features.Funds.Queries.GetFund;

public sealed record GetFundQuery(string Code) : IRequest<ApiResponse<FundDetailDto>>;
