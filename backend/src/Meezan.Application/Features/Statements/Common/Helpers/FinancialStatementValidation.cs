namespace Meezan.Application.Features.Statements.Common.Helpers;

public static class FinancialStatementValidation
{
    private static readonly HashSet<string> AllowedQuarters = new(StringComparer.OrdinalIgnoreCase) { "Q1", "Q2", "Q3", "Q4" };
    private static readonly HashSet<string> AllowedTypes = new(StringComparer.OrdinalIgnoreCase) { "Consolidated", "Standalone" };
    private static readonly HashSet<string> AllowedExtensions = new(StringComparer.OrdinalIgnoreCase) { ".pdf", ".xlsx", ".xls", ".csv" };

    public static string? Validate(string ticker, int year, string quarter, string statementType, string fileName, long fileLength)
    {
        var cleanTicker = ticker?.Trim().ToUpperInvariant() ?? string.Empty;
        if (cleanTicker.Length is < 2 or > 16 || !cleanTicker.All(char.IsLetterOrDigit))
            return "Invalid stock ticker.";

        if (year is < 2000 or > 2100)
            return "Year must be between 2000 and 2100.";

        if (string.IsNullOrWhiteSpace(quarter) || !AllowedQuarters.Contains(quarter.Trim()))
            return "Quarter must be one of Q1, Q2, Q3, or Q4.";

        if (string.IsNullOrWhiteSpace(statementType) || !AllowedTypes.Contains(statementType.Trim()))
            return "Statement type must be Consolidated or Standalone.";

        if (fileLength <= 0)
            return "Uploaded file is empty.";

        var extension = Path.GetExtension(fileName ?? string.Empty);
        if (string.IsNullOrWhiteSpace(extension) || !AllowedExtensions.Contains(extension))
            return "Only PDF and Excel (.pdf, .xlsx, .xls, .csv) financial statement files are supported.";

        return null;
    }

    public static string NormalizeQuarter(string quarter) => quarter.Trim().ToUpperInvariant();

    public static string NormalizeStatementType(string statementType) =>
        statementType.Trim().Equals("Standalone", StringComparison.OrdinalIgnoreCase) ? "Standalone" : "Consolidated";
}
