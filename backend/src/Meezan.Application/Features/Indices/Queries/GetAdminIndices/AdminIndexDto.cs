namespace Meezan.Application.Features.Indices.Queries.GetAdminIndices;

/// <param name="WeightsTotal">About 100 when the weights are complete; missing when there are none.</param>
public sealed record AdminIndexDto(string Code, string Name, int Stocks, decimal? WeightsTotal, decimal? Value, DateTime? ValuedAt);
