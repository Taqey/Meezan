using MediatR;
using Meezan.Application.Common.Models.Response;
using Meezan.Application.V1.Contracts.Market;

namespace Meezan.Application.V1.Market.Queries.GetFundCategories;

public sealed record GetFundCategoriesQuery : IRequest<ApiResponse<IReadOnlyList<FundCategoryDto>>>;
