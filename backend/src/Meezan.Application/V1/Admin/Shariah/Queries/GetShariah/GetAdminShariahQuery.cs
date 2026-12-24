using MediatR;
using Meezan.Application.Common.Models.Response;
using Meezan.Application.V1.Contracts.Admin;

namespace Meezan.Application.V1.Admin.Shariah.Queries.GetShariah;

public sealed record GetAdminShariahQuery(string Ticker) : IRequest<ApiResponse<AdminShariahDto>>;
