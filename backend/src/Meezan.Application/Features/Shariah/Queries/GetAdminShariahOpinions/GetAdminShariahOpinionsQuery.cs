using MediatR;
using Meezan.Application.Common.Interfaces.Admin;
using Meezan.Application.Common.Models.Response;

namespace Meezan.Application.Features.Shariah.Queries.GetAdminShariahOpinions;

public sealed record GetAdminShariahOpinionsQuery(string Ticker) : IRequest<ApiResponse<AdminShariahOpinionsResponse>>;
