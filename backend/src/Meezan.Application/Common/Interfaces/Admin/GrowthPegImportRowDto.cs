using Meezan.Application.Common.Results;

namespace Meezan.Application.Common.Interfaces.Admin;

public sealed record GrowthPegImportRowDto(
    string Ticker,
    decimal? EarningsGrowthRate,
    decimal? EpsGrowthRate,
    decimal? PegRatio);
