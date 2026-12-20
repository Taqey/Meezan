using MediatR;
using Meezan.Application.Common.Models.Response;

namespace Meezan.Application.Features.Funds.Caching.Commands.ClearFundCache;

public sealed record ClearFundCacheCommand : IRequest<ApiResponse<string>>;
