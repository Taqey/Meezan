using Meezan.Application.Common.Models;
using Meezan.Application.Features.Funds.Common.Models;
using Meezan.Application.Features.Funds.Queries.GetAdminFund;
using Meezan.Application.Features.Funds.Queries.GetAdminFundCategories;
using Meezan.Application.Features.Funds.Queries.GetAdminFunds;
using Meezan.Application.Features.Funds.Queries.GetFundManagers;
using Meezan.Application.Features.Funds.Queries.GetFundSummary;

namespace Meezan.Application.Common.Interfaces.ReadServices;

public interface IFundAdminReadService
{
    Task<PageDto<AdminFundRowDto>> GetFundsAsync(AdminFundFilter filter, CancellationToken cancellationToken = default);
    Task<AdminFundDto?> GetFundAsync(string code, CancellationToken cancellationToken = default);
    Task<AdminFundSummaryDto> GetSummaryAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyList<AdminManagerDto>> GetManagersAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyList<AdminFundCategoryDto>> GetCategoriesAsync(CancellationToken cancellationToken = default);
}
