using MediatR;
using Meezan.Application.Common.Models;

namespace Meezan.Application.Features.Watchlist.Queries.GetFavouriteDividends;

public sealed record GetFavouriteDividendsQuery : IRequest<ApiResponse<IReadOnlyList<FavouriteDividendDto>>>;
