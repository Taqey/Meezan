using Meezan.Application.Features.Indices.Common.Models;

namespace Meezan.Application.Common.Interfaces.Files;

public interface IIndexFileReader
{
    /// <summary>Rows of the exchange's file (Excel, or the web table it saves as .xls). Null when it is neither.</summary>
    Task<IReadOnlyList<IndexFileRow>?> ReadAsync(Stream file, string fileName, CancellationToken cancellationToken = default);
}
