namespace Meezan.Infrastructure.DataSources.Indices.MemberFiles;

public interface IExcelParserService
{
    Task<List<ParsedConstituentDto>> ParseIndexConstituentsAsync(Stream stream, string fileName, CancellationToken cancellationToken = default);
}
