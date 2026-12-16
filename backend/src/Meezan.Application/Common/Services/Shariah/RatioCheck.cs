namespace Meezan.Application.Common.Services.Shariah;

public sealed record RatioCheck(
    string Key,
    decimal? Value,
    decimal Max,
    bool HasData,
    bool Passed,
    string Outcome);
