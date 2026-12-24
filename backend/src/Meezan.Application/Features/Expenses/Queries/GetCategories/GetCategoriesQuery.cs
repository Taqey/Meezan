using MediatR;
using Meezan.Application.Common.Models;

namespace Meezan.Application.Features.Expenses.Queries.GetCategories;

public sealed record GetCategoriesQuery : IRequest<ApiResponse<IReadOnlyList<CategoryDto>>>;
