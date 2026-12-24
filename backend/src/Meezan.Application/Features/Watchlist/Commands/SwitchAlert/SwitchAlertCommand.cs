using MediatR;
using Meezan.Application.Common.Behaviors;
using Meezan.Application.Common.Models;

namespace Meezan.Application.Features.Watchlist.Commands.SwitchAlert;

public sealed record SwitchAlertCommand(long Id, bool IsOn) : IRequest<ApiResponse>, IChangesUserData;
