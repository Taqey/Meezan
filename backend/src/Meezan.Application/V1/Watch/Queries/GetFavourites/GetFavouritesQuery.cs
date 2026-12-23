using MediatR;
using Meezan.Application.Common.Models.Response;
using Meezan.Application.V1.Contracts.Account;

namespace Meezan.Application.V1.Watch.Queries.GetFavourites;

public sealed record GetFavouritesQuery : IRequest<ApiResponse<IReadOnlyList<FavouriteDto>>>;
