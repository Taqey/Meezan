using Meezan.Application.Features.Assistant.Common.Models;

namespace Meezan.Application.Common.Interfaces.ReadServices;

public interface IAssumptionReadService
{
    Task<AssumptionSet> GetAsync(CancellationToken cancellationToken = default);
}
