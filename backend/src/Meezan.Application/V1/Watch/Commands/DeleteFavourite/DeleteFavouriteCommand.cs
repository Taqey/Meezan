using MediatR;
using Meezan.Application.Common.Models.Response;
using Meezan.Application.V1.Contracts.Account;

namespace Meezan.Application.V1.Watch.Commands.DeleteFavourite;

public sealed record DeleteFavouriteCommand(FavouriteKind Kind, string Code) : IRequest<ApiResponse>;
