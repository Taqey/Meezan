using Meezan.Application.Common.Models;

namespace Meezan.Application.Features.DataSources.Common.Models;

public sealed record FundGapAnalysis(PricePoint? MissingFromPerformance, int InternalGapCount, bool NeedsSourceFetch);
