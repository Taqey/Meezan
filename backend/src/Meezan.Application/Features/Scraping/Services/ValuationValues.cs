namespace Meezan.Application.Features.Scraping.Services;

internal sealed record ValuationValues(
    decimal? Eps,
    decimal? PeRatio,
    decimal? BookValue,
    decimal? PbRatio,
    decimal? ClosingPrice)
{
    public bool HasAnyValue =>
        Eps.HasValue ||
        PeRatio.HasValue ||
        BookValue.HasValue ||
        PbRatio.HasValue ||
        ClosingPrice.HasValue;
}
