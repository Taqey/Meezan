namespace Meezan.Application.Features.Funds.Categories.Queries.GetFundCategoryOverrides;

using MediatR;
using Meezan.Application.Common.Models.Response;
using Meezan.Domain.Entities;

public record GetFundCategoryOverridesQuery(int FundId) : IRequest<ApiResponse<List<FundCategoryOverride>>>;
