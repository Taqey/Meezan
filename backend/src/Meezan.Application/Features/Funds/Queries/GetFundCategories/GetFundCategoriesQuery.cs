using MediatR;
using Meezan.Application.Common.Models;
using Meezan.Application.Features.Funds.Common.Dtos;

namespace Meezan.Application.Features.Funds.Queries.GetFundCategories;

public sealed record GetFundCategoriesQuery : IRequest<ApiResponse<IReadOnlyList<FundCategoryDto>>>;
