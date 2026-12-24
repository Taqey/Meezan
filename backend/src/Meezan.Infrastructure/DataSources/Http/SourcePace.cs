namespace Meezan.Infrastructure.DataSources.Http;

/// <summary>How long to wait between two pages of the same site. Its robots.txt asks for 5 seconds.</summary>
public sealed record SourcePace(TimeSpan BetweenPages);
