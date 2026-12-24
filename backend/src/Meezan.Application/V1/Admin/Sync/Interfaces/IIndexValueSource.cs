namespace Meezan.Application.V1.Admin.Sync.Interfaces;

public interface IIndexValueSource
{
    Task<IReadOnlyList<SourceIndexValue>> GetAsync(IReadOnlyCollection<string> codes, CancellationToken cancellationToken = default);
}
