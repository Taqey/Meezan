using MediatR;
using Meezan.Application.Common.Models;

namespace Meezan.Application.Features.Funds.Commands.EvictFundCache;

/// <summary>Drops every cached answer about funds. They fill again on the next read, so there is nothing to rebuild.</summary>
public sealed record EvictFundCacheCommand : IRequest<ApiResponse>;
