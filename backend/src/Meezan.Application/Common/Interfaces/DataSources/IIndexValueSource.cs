using Meezan.Application.Features.DataSources.Common.Models;

namespace Meezan.Application.Common.Interfaces.DataSources;

public interface IIndexValueSource
{
    Task<IReadOnlyList<SourceIndexValue>> GetAsync(IReadOnlyCollection<string> codes, CancellationToken cancellationToken = default);
}
