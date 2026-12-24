namespace Meezan.Application.Features.DataSources.Common.Models;

/// <summary>A company's numbers from its page.</summary>
public sealed record SourceAccounts(decimal? Eps, decimal? Bvps, long? SharesOutstanding, decimal? NominalValue, string Source);
