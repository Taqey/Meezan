using Meezan.Application.Common.Interfaces.Files;
using Meezan.Application.Features.Indices.Common.Models;
using Meezan.Infrastructure.DataSources.Indices.MemberFiles;

namespace Meezan.Infrastructure.AdminV1.Files;

/// <summary>The existing parser of the exchange's files, behind the new interface.</summary>
internal sealed class IndexFileReader(IExcelParserService parser) : IIndexFileReader
{
    public async Task<IReadOnlyList<IndexFileRow>?> ReadAsync(Stream file, string fileName, CancellationToken cancellationToken = default)
    {
        try
        {
            var rows = await parser.ParseIndexConstituentsAsync(file, fileName, cancellationToken);
            return [.. rows.Select(x => new IndexFileRow(x.RowNumber, Clean(x.Ticker) ?? Clean(x.SymbolCode), Clean(x.NameAr), Clean(x.NameEn), Clean(x.SectorAr), Clean(x.SectorEn), x.Weight))];
        }
        catch (Exception exception) when (exception is not OperationCanceledException)
        {
            // Every kind of broken file ends here; the parser has no error of its own for it.
            return null;
        }
    }

    private static string? Clean(string? text) => string.IsNullOrWhiteSpace(text) ? null : text.Trim();
}
