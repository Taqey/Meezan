namespace Meezan.Infrastructure.Integrations.Scraping.Clients;

public sealed record BulkSupportResistanceRow(
    string CompanyNameAr,
    decimal? LastPrice,
    decimal? ChangePct,
    decimal? S1,
    decimal? R1,
    string? LastUpdateText);
