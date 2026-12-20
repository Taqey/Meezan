using MediatR;
using Meezan.Application.Common.Models.Caching;
using Meezan.Application.Common.Models.Response;

namespace Meezan.Application.Features.Funds.Caching.Queries.GetFundCacheStatus;

public sealed record GetFundCacheStatusQuery : IRequest<ApiResponse<CacheStatusDto>>;
