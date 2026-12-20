using MediatR;
using Meezan.Application.Common.Models.Response;

namespace Meezan.Application.Features.Funds.Categories.Queries.GetFundCategoryStatus;

public sealed record GetFundCategoryStatusQuery(int FundId) : IRequest<ApiResponse<List<FundCategoryStatusDto>?>>;
