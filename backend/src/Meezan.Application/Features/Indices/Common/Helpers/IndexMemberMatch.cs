using Meezan.Domain.Entities.Stocks;

namespace Meezan.Application.Features.Indices.Common.Helpers;

public sealed record IndexMemberMatch(Stock Stock, decimal? WeightPct);
