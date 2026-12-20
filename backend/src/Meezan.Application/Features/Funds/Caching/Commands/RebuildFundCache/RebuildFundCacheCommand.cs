using MediatR;
using Meezan.Application.Common.Models.Response;

namespace Meezan.Application.Features.Funds.Caching.Commands.RebuildFundCache;

public sealed record RebuildFundCacheCommand : IRequest<ApiResponse<string>>;
