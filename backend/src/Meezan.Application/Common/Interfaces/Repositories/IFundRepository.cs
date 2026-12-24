using Meezan.Domain.Entities.Funds;

namespace Meezan.Application.Common.Interfaces.Repositories;

public interface IFundRepository
{
    Task<int?> FindIdAsync(string code, CancellationToken cancellationToken = default);

    /// <summary>With its category.</summary>
    Task<Fund?> GetAsync(string code, CancellationToken cancellationToken = default);
    Task<Fund?> GetWithPerformanceAsync(string code, CancellationToken cancellationToken = default);

    /// <summary>With their categories. Codes that match nothing are left out.</summary>
    Task<List<Fund>> GetByCodesAsync(IReadOnlyCollection<string> codes, CancellationToken cancellationToken = default);
    Task<List<Fund>> GetByCategoryAsync(int categoryId, CancellationToken cancellationToken = default);
    Task<List<Fund>> GetByManagerAsync(int managerId, CancellationToken cancellationToken = default);

    /// <summary>With prices, returns and category. Null means every fund.</summary>
    Task<List<Fund>> GetManyWithNumbersAsync(IReadOnlyCollection<string>? codes, CancellationToken cancellationToken = default);
    Task<List<string>> GetAllCodesAsync(CancellationToken cancellationToken = default);

    /// <summary>Every fund with its company and category, to tell whether another one is new.</summary>
    Task<List<Fund>> GetAllWithManagersAsync(CancellationToken cancellationToken = default);
    Task<List<FundCategory>> GetCategoriesAsync(CancellationToken cancellationToken = default);
    Task<List<AssetManager>> GetManagersAsync(CancellationToken cancellationToken = default);
    Task<FundCategory?> GetCategoryAsync(string slug, CancellationToken cancellationToken = default);
    Task<AssetManager?> GetManagerAsync(string code, CancellationToken cancellationToken = default);
    void Add(Fund fund);
    void Add(FundCategory category);
    void Add(AssetManager manager);
    void Remove(FundCategory category);
}
