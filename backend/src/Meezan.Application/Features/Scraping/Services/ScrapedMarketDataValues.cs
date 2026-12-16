namespace Meezan.Application.Features.Scraping.Services;

public record ScrapedMarketDataValues(
    decimal? Eps,
    decimal? PeRatio,
    decimal? BookValue,
    decimal? PbRatio
);
