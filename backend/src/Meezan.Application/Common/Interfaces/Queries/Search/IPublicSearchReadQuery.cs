namespace Meezan.Application.Common.Interfaces.Queries.Search;

public interface IPublicSearchReadQuery
{
    Task<PublicSearchResultDto> SearchAsync(string term, CancellationToken ct = default);
}
