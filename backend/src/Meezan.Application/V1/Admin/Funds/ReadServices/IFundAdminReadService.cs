using Meezan.Application.V1.Contracts.Admin;
using Meezan.Application.V1.Contracts.Common;

namespace Meezan.Application.V1.Admin.Funds.ReadServices;

public interface IFundAdminReadService
{
    Task<PageDto<AdminFundRowDto>> GetFundsAsync(AdminFundFilter filter, CancellationToken cancellationToken = default);
    Task<AdminFundDto?> GetFundAsync(string code, CancellationToken cancellationToken = default);
    Task<AdminFundSummaryDto> GetSummaryAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyList<AdminManagerDto>> GetManagersAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyList<AdminFundCategoryDto>> GetCategoriesAsync(CancellationToken cancellationToken = default);
}
