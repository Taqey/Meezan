using MediatR;
using Meezan.Application.Common.Models.Response;
using Meezan.Application.V1.Contracts.Common;
using Meezan.Application.V1.Contracts.Market;

namespace Meezan.Application.V1.Market.Queries.GetFunds;

public sealed record GetFundsQuery(FundQuery Query) : IRequest<ApiResponse<PageDto<FundRowDto>>>;
