namespace Meezan.Domain.Services;

public sealed record SectorContributorItem(
    string Stock,
    decimal Weight,
    decimal Change,
    decimal Contribution);
