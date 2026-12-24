using MediatR;
using Meezan.Application.Common.Models;

namespace Meezan.Application.Features.Funds.Queries.GetAdminFundCategories;

public sealed record GetAdminFundCategoriesQuery : IRequest<ApiResponse<IReadOnlyList<AdminFundCategoryDto>>>;
