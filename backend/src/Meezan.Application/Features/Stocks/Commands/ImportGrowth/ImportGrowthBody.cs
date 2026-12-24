namespace Meezan.Application.Features.Stocks.Commands.ImportGrowth;

public sealed record ImportGrowthBody(DateOnly AsOf, string Source, IReadOnlyList<GrowthRowBody> Rows);
