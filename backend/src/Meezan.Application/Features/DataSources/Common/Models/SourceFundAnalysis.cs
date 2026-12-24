using Meezan.Application.Common.Models;

namespace Meezan.Application.Features.DataSources.Common.Models;

public sealed record SourceFundAnalysis(FundScores Scores, decimal? Volatility, decimal? MaxDrawdown, decimal? Consistency);
