using MediatR;
using Meezan.Application.Common.Models;

namespace Meezan.Application.Features.Watchlist.Commands.AddFavourite;

/// <summary>Adding the same one again changes nothing.</summary>
public sealed record AddFavouriteCommand(WatchBody Body) : IRequest<ApiResponse>;
