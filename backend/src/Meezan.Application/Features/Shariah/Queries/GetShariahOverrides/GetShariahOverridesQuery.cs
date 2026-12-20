using MediatR;
using Meezan.Application.Common.Interfaces.Admin;
using Meezan.Application.Common.Models.Response;

namespace Meezan.Application.Features.Shariah.Queries.GetShariahOverrides;

public sealed record GetShariahOverridesQuery(string Ticker) : IRequest<ApiResponse<ShariahOverridesDto>>;
