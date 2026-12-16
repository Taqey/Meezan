namespace Meezan.Application.Features.Scraping.Services;

public record FairValueMethodResult(
    string Name,
    decimal Value,
    bool IsOutlier
);
