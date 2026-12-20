namespace Meezan.Application.Features.Scraping.Commands.RunCombinedScrape.Helpers;

public static class ScrapeSummaryBuilder
{
    public static string? BuildErrorSummary(
        IReadOnlyCollection<string> staleTickers,
        IReadOnlyCollection<string> errors,
        string? fatalError)
    {
        string? staleNote = staleTickers.Count > 0
            ? $"Stale Mubasher date staged as-is for {staleTickers.Count} stock(s) " +
              "(review via removal-candidates checklist, no auto-action taken): " +
              string.Join(", ", staleTickers.Take(20)) + (staleTickers.Count > 20 ? "…" : "")
            : null;

        string? errorSummary = errors.Count > 0 ? string.Join("; ", errors) : null;
        if (staleNote is not null)
            errorSummary = staleNote + (errorSummary is not null ? "; " + errorSummary : "");
        if (fatalError is not null)
            errorSummary = fatalError + (errorSummary is not null ? $"; Scrape errors: {errorSummary}" : "");

        if (errorSummary is { Length: > 4000 })
        {
            errorSummary = errorSummary.Substring(0, 3997) + "...";
        }

        return errorSummary;
    }
}
