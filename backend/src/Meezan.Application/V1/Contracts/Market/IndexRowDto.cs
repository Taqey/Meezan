namespace Meezan.Application.V1.Contracts.Market;

public sealed record IndexRowDto(
    string Code,
    string Name,
    int Stocks,
    decimal? Value = null,
    decimal? ChangePct = null);
