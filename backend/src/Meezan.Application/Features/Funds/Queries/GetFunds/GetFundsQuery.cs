using MediatR;
using Meezan.Application.Common.Models;
using Meezan.Application.Features.Funds.Common.Dtos;

namespace Meezan.Application.Features.Funds.Queries.GetFunds;

public sealed record GetFundsQuery(FundQuery Query) : IRequest<ApiResponse<PageDto<FundRowDto>>>;
