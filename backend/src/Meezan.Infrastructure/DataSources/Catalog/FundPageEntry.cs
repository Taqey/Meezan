namespace Meezan.Infrastructure.DataSources.Catalog;

/// <summary>One line of FundPages.json.</summary>
/// <param name="Id">The source's own number.</param>
/// <param name="Page">The last part of its address.</param>
internal sealed record FundPageEntry(string Code, long Id, string Page);
