using Meezan.Domain.Market;

namespace Meezan.Application.Common.Interfaces.Persistence.V1;

public interface IFundRepository
{
    Task<int?> FindIdAsync(string code, CancellationToken cancellationToken = default);

    /// <summary>With its category.</summary>
    Task<Fund?> GetAsync(string code, CancellationToken cancellationToken = default);
    Task<Fund?> GetWithPerformanceAsync(string code, CancellationToken cancellationToken = default);
    Task<FundCategory?> GetCategoryAsync(string slug, CancellationToken cancellationToken = default);
    Task<AssetManager?> GetManagerAsync(string code, CancellationToken cancellationToken = default);
    void Add(Fund fund);
    void Add(FundCategory category);
    void Add(AssetManager manager);
}
