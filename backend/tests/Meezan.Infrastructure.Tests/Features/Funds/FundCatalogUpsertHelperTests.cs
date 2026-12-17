using Meezan.Application.Common.Models.Funds;
using Meezan.Domain.Entities;
using Meezan.Infrastructure.Funds.Sync;
using Meezan.Infrastructure.Persistence;
using Meezan.Infrastructure.Persistence.Repositories.Funds;
using Microsoft.EntityFrameworkCore;

namespace Meezan.Infrastructure.Tests.Features.Funds;

public class FundCatalogUpsertHelperTests
{
    private static ApplicationDbContext CreateDb(string name)
    {
        var opts = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(name)
            .Options;
        return new ApplicationDbContext(opts);
    }

    [Fact]
    public async Task UpsertAsync_InsertsNewFundAndPreservesManualNameOnUpdate()
    {
        var dbName = Guid.NewGuid().ToString();
        var helper = new FundCatalogUpsertHelper();

        await using (var db = CreateDb(dbName))
        {
            var repo = new FundRepository(db);
            var dto = new SndukFundDto
            {
                Id = 42,
                PublicId = "pub-42",
                Slug = "az-gold",
                Name = "صندوق إيه زد جولد",
                NameEn = "AZ Gold",
                Code = "AZG",
                IsIslamic = true,
                CurrentPrice = "15.5",
                Returns = new SndukReturnsDto { Y1 = "25.4" }
            };

            var inserted = await helper.UpsertAsync(repo, dto);
            Assert.True(inserted.Id > 0);
            Assert.Equal("صندوق إيه زد جولد", inserted.NameAr);
            Assert.Equal(15.5m, inserted.CurrentPrice);
            Assert.Equal(25.4m, inserted.Return1Y);

            inserted.NameAr = "اسم يدوي";
            inserted.IsNameManuallyEdited = true;
            repo.Update(inserted);
            await repo.SaveChangesAsync();
        }

        await using (var db = CreateDb(dbName))
        {
            var repo = new FundRepository(db);
            var updatedDto = new SndukFundDto
            {
                Id = 42,
                PublicId = "pub-42",
                Slug = "az-gold",
                Name = "اسم جديد من المصدر",
                NameEn = "AZ Gold Updated",
                Code = "AZG",
                CurrentPrice = "16.0"
            };

            var updated = await helper.UpsertAsync(repo, updatedDto);
            Assert.Equal("اسم يدوي", updated.NameAr);
            Assert.Equal(16.0m, updated.CurrentPrice);
        }
    }
}
