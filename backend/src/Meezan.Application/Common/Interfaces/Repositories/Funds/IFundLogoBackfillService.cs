

namespace Meezan.Application.Common.Interfaces.Repositories.Funds;

public interface IFundLogoBackfillService
{
    Task<int> BackfillLogosAsync(CancellationToken cancellationToken = default);
}
