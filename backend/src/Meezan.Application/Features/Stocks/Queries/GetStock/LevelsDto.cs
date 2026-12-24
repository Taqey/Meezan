namespace Meezan.Application.Features.Stocks.Queries.GetStock;

public sealed record LevelsDto(
    decimal S2,
    decimal S1,
    decimal Pivot,
    decimal R1,
    decimal R2);
