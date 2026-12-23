using MediatR;
using Meezan.Application.Common.Models.Response;
using Meezan.Application.V1.Contracts.Account;

namespace Meezan.Application.V1.Watch.Queries.GetAlerts;

public sealed record GetAlertsQuery : IRequest<ApiResponse<IReadOnlyList<AlertDto>>>;
