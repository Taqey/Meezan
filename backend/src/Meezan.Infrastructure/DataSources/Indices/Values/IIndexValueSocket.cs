namespace Meezan.Infrastructure.DataSources.Indices.Values;

/// <summary>Two of the indices come over a web socket only.</summary>
public interface IIndexValueSocket
{
    Task<IndexSocketValue?> GetAsync(string symbol, CancellationToken cancellationToken);
}
