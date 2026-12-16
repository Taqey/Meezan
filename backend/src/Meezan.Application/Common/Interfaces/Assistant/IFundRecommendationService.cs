namespace Meezan.Application.Common.Interfaces.Assistant;

public interface IFundRecommendationService
{
    Task<IReadOnlyList<object>> RecommendAsync(IReadOnlyList<string> buckets, bool halalOnly, CancellationToken ct);
}
