using Meezan.Application.Features.Statements.Common.Helpers;

namespace Meezan.UnitTests.Application;

public sealed class FinancialStatementValidationTests
{
    [Theory]
    [InlineData("COMI", 2025, "Q4", "Consolidated", "report.pdf", 1024, true)]
    [InlineData("TMGH", 2026, "Q1", "Standalone", "fs.xlsx", 2048, true)]
    [InlineData("HRHO", 2024, "Q2", "Consolidated", "fs.xls", 512, true)]
    [InlineData("", 2025, "Q4", "Consolidated", "report.pdf", 1024, false)]
    [InlineData("COMI", 1995, "Q4", "Consolidated", "report.pdf", 1024, false)]
    [InlineData("COMI", 2025, "Q5", "Consolidated", "report.pdf", 1024, false)]
    [InlineData("COMI", 2025, "Q4", "Other", "report.pdf", 1024, false)]
    [InlineData("COMI", 2025, "Q4", "Consolidated", "report.exe", 1024, false)]
    [InlineData("COMI", 2025, "Q4", "Consolidated", "report.pdf", 0, false)]
    public void Validates_financial_statement_upload_inputs(
        string ticker,
        int year,
        string quarter,
        string statementType,
        string fileName,
        long fileLength,
        bool valid)
    {
        var error = FinancialStatementValidation.Validate(ticker, year, quarter, statementType, fileName, fileLength);
        Assert.Equal(valid, error is null);
    }
}
