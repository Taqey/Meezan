using Meezan.Application.Common.Exceptions;
using Meezan.Application.Features.DataSources.Common.Models;

namespace Meezan.Application.Common.Interfaces.DataSources;

/// <summary>Where funds come from: one public page for each, asked one at a time with a pause. A page that fails gives nothing.</summary>
public interface IFundSource
{
    /// <summary>The pages the source lists. It does not list all of its funds.</summary>
    /// <exception cref="SourceRefusedException">The site said no.</exception>
    Task<IReadOnlyList<string>> GetPagesAsync(CancellationToken cancellationToken = default);

    /// <exception cref="SourceRefusedException">The site said no.</exception>
    Task<SourceFund?> GetAsync(string page, CancellationToken cancellationToken = default);
}
