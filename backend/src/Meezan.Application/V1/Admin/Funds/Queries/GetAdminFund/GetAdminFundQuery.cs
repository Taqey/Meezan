using MediatR;
using Meezan.Application.Common.Models.Response;
using Meezan.Application.V1.Contracts.Admin;

namespace Meezan.Application.V1.Admin.Funds.Queries.GetAdminFund;

public sealed record GetAdminFundQuery(string Code) : IRequest<ApiResponse<AdminFundDto>>;
