using Meezan.Domain.Entities;
using Meezan.Domain.Enums;
using Meezan.Infrastructure.BackgroundJobs.Jobs;
using Meezan.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;

namespace Meezan.Infrastructure.Tests.Features.Sectors;

public class SectorDailyServiceTests
{
    private static ApplicationDbContext CreateDb(string name)
    {
        var opts = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(name)
            .Options;
        return new ApplicationDbContext(opts);
    }

    [Fact]
    public async Task CalculateAsync_ComputesSectorDailyAndQueryMethodsReturnLatestAndHistory()
    {
        var dbName = Guid.NewGuid().ToString();
        var tradingDate = new DateOnly(2026, 12, 16);

        await using (var db = CreateDb(dbName))
        {
            var sector = new Sector { Id = 1, NameAr = "بنوك", NameEn = "Banks" };
            db.Sectors.Add(sector);

            var stock1 = new Stock
            {
                Id = 10,
                Ticker = "COMI",
                NameAr = "التجاري الدولي",
                SectorId = 1,
                IsActive = true,
                DataStatus = StockDataStatus.Active,
                MarketData = new StockMarketData
                {
                    StockId = 10,
                    ClosingPrice = 100m,
                    SharesOutstanding = 1_000_000m,
                    Currency = "EGP"
                },
                SupportResistance = new StockSupportResistance
                {
                    StockId = 10,
                    ChangePct = 2.0m
                }
            };
            var stock2 = new Stock
            {
                Id = 11,
                Ticker = "CIEB",
                NameAr = "كريدي أجريكول",
                SectorId = 1,
                IsActive = true,
                DataStatus = StockDataStatus.Active,
                MarketData = new StockMarketData
                {
                    StockId = 11,
                    ClosingPrice = 20m,
                    SharesOutstanding = 500_000m,
                    Currency = "EGP"
                },
                SupportResistance = new StockSupportResistance
                {
                    StockId = 11,
                    ChangePct = -1.0m
                }
            };
            db.Stocks.AddRange(stock1, stock2);
            await db.SaveChangesAsync();

            var service = new SectorDailyService(db, NullLogger<SectorDailyService>.Instance);
            var calculated = await service.CalculateAsync(tradingDate, triggeredBy: "UnitTest");

            Assert.Single(calculated);
            Assert.Equal(1, calculated[0].SectorId);
            Assert.Equal(2, calculated[0].StocksUsed);
            Assert.Equal(1, calculated[0].Advancers);
            Assert.Equal(1, calculated[0].Decliners);

            var latestPerSector = await service.GetLatestPerSectorAsync();
            Assert.Single(latestPerSector);
            Assert.Equal(tradingDate, latestPerSector[0].TradingDate);

            var latestForSector = await service.GetLatestForSectorAsync(1);
            Assert.NotNull(latestForSector);
            Assert.Equal(1, latestForSector!.SectorId);

            var history = await service.GetHistoryForSectorAsync(1, 10);
            Assert.Single(history);
        }
    }
}
