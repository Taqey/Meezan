namespace Meezan.Application.V1.Admin.Sync.Interfaces;

/// <summary>A company's numbers from its page.</summary>
public sealed record SourceAccounts(decimal? Eps, decimal? Bvps, long? SharesOutstanding, decimal? NominalValue, string Source);
