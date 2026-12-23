using MediatR;
using Meezan.Application.Common.Models.Response;
using Meezan.Application.V1.Contracts.Money;

namespace Meezan.Application.V1.Money.Queries.GetCategories;

public sealed record GetCategoriesQuery : IRequest<ApiResponse<IReadOnlyList<CategoryDto>>>;
