namespace Meezan.Infrastructure.DataSources.Indices.MemberFiles;

public interface IIndexFileParser
{
    Task<List<IndexFileMember>> ParseIndexConstituentsAsync(Stream stream, string fileName, CancellationToken cancellationToken = default);
}
