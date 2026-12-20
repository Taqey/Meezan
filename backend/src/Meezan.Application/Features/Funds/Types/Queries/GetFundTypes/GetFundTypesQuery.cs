using MediatR;
using Meezan.Application.Common.Models.Response;
using Meezan.Application.Features.Funds.Types.Dtos;

namespace Meezan.Application.Features.Funds.Types.Queries.GetFundTypes;

public sealed record GetFundTypesQuery : IRequest<ApiResponse<List<FundTypeOptionDto>>>;
