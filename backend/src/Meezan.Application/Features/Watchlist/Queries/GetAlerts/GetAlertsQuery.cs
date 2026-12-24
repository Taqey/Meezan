using MediatR;
using Meezan.Application.Common.Models;

namespace Meezan.Application.Features.Watchlist.Queries.GetAlerts;

public sealed record GetAlertsQuery : IRequest<ApiResponse<IReadOnlyList<AlertDto>>>;
