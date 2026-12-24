using Meezan.Application.Common.Interfaces.Persistence.V1;

namespace Meezan.Application.V1.Admin.Sync.Interfaces;

public sealed record SourceFundAnalysis(FundScores Scores, decimal? Volatility, decimal? MaxDrawdown, decimal? Consistency);
