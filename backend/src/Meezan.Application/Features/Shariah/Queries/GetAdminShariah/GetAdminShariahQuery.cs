using MediatR;
using Meezan.Application.Common.Models;

namespace Meezan.Application.Features.Shariah.Queries.GetAdminShariah;

public sealed record GetAdminShariahQuery(string Ticker) : IRequest<ApiResponse<AdminShariahDto>>;
