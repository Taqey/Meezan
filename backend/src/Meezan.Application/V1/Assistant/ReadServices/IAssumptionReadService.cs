namespace Meezan.Application.V1.Assistant.ReadServices;

public interface IAssumptionReadService
{
    Task<AssumptionSet> GetAsync(CancellationToken cancellationToken = default);
}
