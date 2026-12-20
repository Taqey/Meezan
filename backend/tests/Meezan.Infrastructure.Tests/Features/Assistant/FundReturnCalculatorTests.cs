using Meezan.Application.Features.Assistant.Queries.RecommendFunds.Helpers;
using Meezan.Domain.Entities;

namespace Meezan.Infrastructure.Tests.Features.Assistant;

public sealed class FundReturnCalculatorTests
{
    [Fact]
    public void ComputeYtdReturn_UsesPreviousYearEndAsBasePoint()
    {
        var hist = new List<FundPriceHistory>
        {
            new() { Date = new DateTime(2025, 12, 20), Price = 90m },
            new() { Date = new DateTime(2025, 12, 31), Price = 100m },
            new() { Date = new DateTime(2026, 1, 15), Price = 105m },
            new() { Date = new DateTime(2026, 6, 1), Price = 112.5m }
        };

        var result = FundReturnCalculator.ComputeYtdReturn(hist, new DateTime(2026, 6, 1), 112.5m);

        Assert.Equal(12.5m, result);
    }

    [Fact]
    public void ComputeYtdReturn_FallsBackToFirstPointOfSameYear_WhenNoPreviousYear()
    {
        var hist = new List<FundPriceHistory>
        {
            new() { Date = new DateTime(2026, 2, 1), Price = 200m },
            new() { Date = new DateTime(2026, 6, 1), Price = 230m }
        };

        var result = FundReturnCalculator.ComputeYtdReturn(hist, new DateTime(2026, 6, 1), 230m);

        Assert.Equal(15.0m, result);
    }

    [Fact]
    public void ComputeYtdReturn_ReturnsNull_WhenInsufficientHistoryOrInvalidPrice()
    {
        var single = new List<FundPriceHistory>
        {
            new() { Date = new DateTime(2026, 6, 1), Price = 100m }
        };

        Assert.Null(FundReturnCalculator.ComputeYtdReturn(single, new DateTime(2026, 6, 1), 100m));
        Assert.Null(FundReturnCalculator.ComputeYtdReturn(single, null, 100m));
        Assert.Null(FundReturnCalculator.ComputeYtdReturn(
            [
                new() { Date = new DateTime(2026, 1, 1), Price = 100m },
                new() { Date = new DateTime(2026, 6, 1), Price = 0m }
            ],
            new DateTime(2026, 6, 1),
            0m));
    }

    [Fact]
    public void ComputeReturnSince_UsesFirstPointOnOrAfterStartDate()
    {
        var hist = new List<FundPriceHistory>
        {
            new() { Date = new DateTime(2025, 1, 1), Price = 80m },
            new() { Date = new DateTime(2025, 6, 2), Price = 100m },
            new() { Date = new DateTime(2026, 6, 1), Price = 125m }
        };

        var result = FundReturnCalculator.ComputeReturnSince(hist, new DateTime(2025, 6, 1), 125m);

        Assert.Equal(25.0m, result);
    }

    [Fact]
    public void ComputeReturnSince_ReturnsNull_WhenStartDateIsAfterLatestPointAndMatchesLast()
    {
        var hist = new List<FundPriceHistory>
        {
            new() { Date = new DateTime(2026, 5, 20), Price = 100m },
            new() { Date = new DateTime(2026, 5, 28), Price = 120m }
        };

        var result = FundReturnCalculator.ComputeReturnSince(hist, new DateTime(2026, 5, 29), 120m);

        Assert.Null(result);
    }

    [Fact]
    public void ComputeReturnSince_PicksNextAvailableDateAfterStartDate()
    {
        var hist = new List<FundPriceHistory>
        {
            new() { Date = new DateTime(2026, 1, 1), Price = 100m },
            new() { Date = new DateTime(2026, 1, 10), Price = 110m },
            new() { Date = new DateTime(2026, 6, 1), Price = 121m }
        };

        Assert.Equal(10.0m, FundReturnCalculator.ComputeReturnSince(hist, new DateTime(2026, 1, 5), 121m));
    }

    [Fact]
    public void ComputeReturnSince_ReturnsNull_WhenInsufficientHistory()
    {
        var single = new List<FundPriceHistory>
        {
            new() { Date = new DateTime(2026, 6, 1), Price = 100m }
        };

        Assert.Null(FundReturnCalculator.ComputeReturnSince(single, new DateTime(2026, 1, 1), 100m));
    }
}
