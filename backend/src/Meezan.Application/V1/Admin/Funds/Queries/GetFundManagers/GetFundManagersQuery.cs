using MediatR;
using Meezan.Application.Common.Models.Response;
using Meezan.Application.V1.Contracts.Admin;

namespace Meezan.Application.V1.Admin.Funds.Queries.GetFundManagers;

public sealed record GetFundManagersQuery : IRequest<ApiResponse<IReadOnlyList<AdminManagerDto>>>;
