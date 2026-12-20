using MediatR;
using Meezan.Application.Common.Models.Response;

namespace Meezan.Application.Features.Funds.Types.Queries.GetAdminFundTypes;

public sealed record GetAdminFundTypesQuery(bool IncludeDeleted = false) : IRequest<ApiResponse<List<AdminFundTypeItemDto>>>;
