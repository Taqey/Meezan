namespace Meezan.Application.V1.Contracts.Admin;

public sealed record ImportGrowthBody(DateOnly AsOf, string Source, IReadOnlyList<GrowthRowBody> Rows);
