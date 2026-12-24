using MediatR;
using Meezan.Application.Common.Models.Response;
using Meezan.Application.V1.Contracts.Admin;

namespace Meezan.Application.V1.Admin.Funds.Commands.UpdateFundCategory;

/// <summary>Renames, reorders or moves a category. The slug never changes, because the app and links use it.</summary>
public sealed record UpdateFundCategoryCommand(string Slug, SaveFundCategoryBody Body) : IRequest<ApiResponse>;
