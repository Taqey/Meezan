namespace Meezan.Application.Features.DataSources.Common.Helpers;

/// <param name="Top">The category of the source's kind of fund.</param>
/// <param name="Category">The most exact one the texts agree on; the same as the top one when a person has to look.</param>
/// <param name="IndexCode">The index the name says it follows.</param>
public sealed record FundClass(string Top, string Category, string? IndexCode = null);
