using MediatR;
using Meezan.Application.Common.Behaviors;
using Meezan.Application.Common.Models;

namespace Meezan.Application.Features.Watchlist.Commands.DeleteAlert;

public sealed record DeleteAlertCommand(long Id) : IRequest<ApiResponse>, IChangesUserData;
