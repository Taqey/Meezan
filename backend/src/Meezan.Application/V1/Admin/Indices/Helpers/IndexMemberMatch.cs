using Meezan.Domain.Market;

namespace Meezan.Application.V1.Admin.Indices.Helpers;

public sealed record IndexMemberMatch(Stock Stock, decimal? WeightPct);
