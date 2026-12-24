using MediatR;
using Meezan.Application.Common.Behaviors;
using Meezan.Application.Common.Models;

namespace Meezan.Application.Features.Watchlist.Commands.AddAlert;

public sealed record AddAlertCommand(AlertBody Body) : IRequest<ApiResponse<IdDto>>, IChangesUserData;
