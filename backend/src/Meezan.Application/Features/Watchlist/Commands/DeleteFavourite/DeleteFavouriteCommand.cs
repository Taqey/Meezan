using MediatR;
using Meezan.Application.Common.Models;
using Meezan.Application.Features.Watchlist.Common.Dtos;

namespace Meezan.Application.Features.Watchlist.Commands.DeleteFavourite;

public sealed record DeleteFavouriteCommand(FavouriteKind Kind, string Code) : IRequest<ApiResponse>;
