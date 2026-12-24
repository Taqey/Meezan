using MediatR;
using Meezan.Application.Common.Models;

namespace Meezan.Application.Features.Funds.Queries.GetAdminFund;

public sealed record GetAdminFundQuery(string Code) : IRequest<ApiResponse<AdminFundDto>>;
