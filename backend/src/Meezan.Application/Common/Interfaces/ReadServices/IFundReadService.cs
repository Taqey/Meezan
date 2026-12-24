using Meezan.Application.Features.Funds.Common.Models;
using Meezan.Application.Features.Funds.Queries.GetFund;

namespace Meezan.Application.Common.Interfaces.ReadServices;

public interface IFundReadService
{
    Task<IReadOnlyList<FundCard>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyList<FundCategoryNode>> GetCategoriesAsync(CancellationToken cancellationToken = default);
    Task<FundDetailDto?> GetAsync(string code, CancellationToken cancellationToken = default);

    /// <summary>The description, and the codes of similar funds in order.</summary>
    Task<(string? Description, IReadOnlyList<string> Similar)> GetAboutAsync(string code, CancellationToken cancellationToken = default);
    Task<bool> IsFavouriteAsync(string userId, string code, CancellationToken cancellationToken = default);
}
