using MediatR;
using Meezan.Application.Common.Models.Response;

namespace Meezan.Application.V1.Admin.Funds.Commands.DeleteFundCategory;

/// <summary>Deletes a category. What it holds must go somewhere, so this is also how two categories are merged.</summary>
public sealed record DeleteFundCategoryCommand(string Slug, string? MoveTo) : IRequest<ApiResponse>;
