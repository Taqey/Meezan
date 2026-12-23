using MediatR;
using Meezan.Application.Common.Models.Response;
using Meezan.Application.V1.Contracts.Account;

namespace Meezan.Application.V1.Watch.Commands.AddFavourite;

/// <summary>Adding the same one again changes nothing.</summary>
public sealed record AddFavouriteCommand(WatchBody Body) : IRequest<ApiResponse>;
