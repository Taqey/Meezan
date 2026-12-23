namespace Meezan.Application.V1.Admin.Sync.Interfaces;

public sealed record SourceIndexValue(string Code, decimal Value, decimal? ChangePct, string Source);
