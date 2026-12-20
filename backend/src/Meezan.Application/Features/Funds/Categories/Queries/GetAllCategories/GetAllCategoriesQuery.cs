namespace Meezan.Application.Features.Funds.Categories.Queries.GetAllCategories;

using MediatR;
using Meezan.Application.Common.Models.Response;
using Meezan.Domain.Entities;

public record GetAllCategoriesQuery(bool IncludeDeleted) : IRequest<ApiResponse<List<FundCategory>>>;
