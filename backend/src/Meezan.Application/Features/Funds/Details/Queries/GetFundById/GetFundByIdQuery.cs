using MediatR;
using Meezan.Application.Common.Models.Response;
using Meezan.Application.Features.Funds.Details.Dtos;

namespace Meezan.Application.Features.Funds.Details.Queries.GetFundById;

public sealed record GetFundByIdQuery(int Id) : IRequest<ApiResponse<FundDetailDto>>;
