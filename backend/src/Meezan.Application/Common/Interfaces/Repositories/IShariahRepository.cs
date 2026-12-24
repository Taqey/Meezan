using Meezan.Domain.Entities.Shariah;

namespace Meezan.Application.Common.Interfaces.Repositories;

public interface IShariahRepository
{
    Task<ShariahVerdict?> GetVerdictAsync(int stockId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<ShariahOpinion>> GetOpinionsAsync(int stockId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<ShariahVerdict>> GetEveryVerdictAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyList<ShariahOpinion>> GetEveryOpinionAsync(CancellationToken cancellationToken = default);
    void Add(ShariahVerdict verdict);
    void Add(ShariahOpinion opinion);
    void Remove(ShariahOpinion opinion);
}
