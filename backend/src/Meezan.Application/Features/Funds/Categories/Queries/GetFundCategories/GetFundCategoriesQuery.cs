using MediatR;
using Meezan.Application.Common.Models.Response;
using Meezan.Application.Features.Funds.Categories.Dtos;

namespace Meezan.Application.Features.Funds.Categories.Queries.GetFundCategories;

public sealed record GetFundCategoriesQuery : IRequest<ApiResponse<List<FundCategoryDto>>>;
