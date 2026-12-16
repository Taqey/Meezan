using Meezan.Application.Common.Interfaces.Repositories.Funds;
using Meezan.Domain.Entities;
using Meezan.Domain.Enums;
using Meezan.Infrastructure.Funds.Classification;
using Meezan.Infrastructure.Funds.Sync;
using Microsoft.Extensions.Logging.Abstractions;

namespace Meezan.Infrastructure.Tests.Features.Funds.Sync;

public class FundAutoCategorySynchronizerTests
{
    [Fact]
    public async Task EnsureDefaultCategoriesAsync_SeedsOnlyMissingDefaults_AndNeverRecreatesDeleted()
    {
        var existingDeleted = new FundCategory
        {
            Id = 1,
            Slug = "sharia-compliant",
            NameAr = "Renamed",
            NameEn = "Renamed",
            IsDeleted = true,
            IsAutoDerived = true
        };
        var categoryRepo = new FakeFundCategoryRepository(new[] { existingDeleted });
        var sut = new FundAutoCategorySynchronizer(NullLogger<FundAutoCategorySynchronizer>.Instance);

        await sut.EnsureDefaultCategoriesAsync(categoryRepo, CancellationToken.None);

        Assert.Equal(FundAutoClassification.Defaults.Count, categoryRepo.Categories.Count);
        Assert.Equal("Renamed", existingDeleted.NameAr);
        Assert.True(existingDeleted.IsDeleted);
        Assert.All(
            categoryRepo.Added,
            c =>
            {
                Assert.Equal("AutoSync", c.CreatedBy);
                Assert.True(c.IsAutoDerived);
                Assert.NotEqual("sharia-compliant", c.Slug);
            });
    }

    [Fact]
    public async Task AutoDeriveCategoriesAsync_RespectsManualOverrides_AndPrunesStaleAutoIncludes()
    {
        var catSharia = new FundCategory
        {
            Id = 10,
            Slug = "sharia-compliant",
            IsVisible = true,
            IsDeleted = false,
            IsAutoDerived = true,
            AutoRuleJson = """{"ruleType":"islamic"}"""
        };
        var catEgx30 = new FundCategory
        {
            Id = 20,
            Slug = "index-egx30",
            IsVisible = true,
            IsDeleted = false,
            IsAutoDerived = true,
            AutoRuleJson = """{"keywords":["egx30"],"field":"name"}"""
        };
        var catActive = new FundCategory
        {
            Id = 30,
            Slug = "actively-managed",
            IsVisible = true,
            IsDeleted = false,
            IsAutoDerived = true,
            AutoRuleJson = """{"ruleType":"active"}"""
        };

        var categoryRepo = new FakeFundCategoryRepository(new[] { catSharia, catEgx30, catActive });

        var manualExcludeSharia = new FundCategoryOverride
        {
            FundId = 5,
            CategoryId = 10,
            Action = OverrideAction.Exclude,
            CreatedBy = "admin@meezan.app"
        };
        var staleAutoIncludeEgx30 = new FundCategoryOverride
        {
            FundId = 5,
            CategoryId = 20,
            Action = OverrideAction.Include,
            CreatedBy = "AutoSync"
        };
        var overrideRepo = new FakeFundCategoryOverrideRepository(new[] { manualExcludeSharia, staleAutoIncludeEgx30 });

        var fund = new Fund
        {
            Id = 5,
            NameEn = "General Balanced Fund",
            NameAr = "صندوق متوازن",
            IsIslamic = true,
            Type = FundType.Balanced
        };

        var sut = new FundAutoCategorySynchronizer(NullLogger<FundAutoCategorySynchronizer>.Instance);
        await sut.AutoDeriveCategoriesAsync(fund, categoryRepo, overrideRepo, CancellationToken.None);

        // Sharia matches rule, but manual Exclude wins -> no Include added
        Assert.DoesNotContain(overrideRepo.Added, o => o.CategoryId == 10);
        // EGX30 no longer matches and CreatedBy == "AutoSync" -> deleted
        Assert.Contains(staleAutoIncludeEgx30, overrideRepo.Deleted);
        // Actively-managed matches and has no override -> AutoSync Include added
        var addedActive = Assert.Single(overrideRepo.Added);
        Assert.Equal(30, addedActive.CategoryId);
        Assert.Equal(OverrideAction.Include, addedActive.Action);
        Assert.Equal("AutoSync", addedActive.CreatedBy);
    }

    [Fact]
    public async Task AutoDeriveCategoriesAsync_NeverDeletesManualInclude_WhenAutoRuleStopsMatching()
    {
        var catEgx30 = new FundCategory
        {
            Id = 20,
            Slug = "index-egx30",
            IsVisible = true,
            IsDeleted = false,
            IsAutoDerived = true,
            AutoRuleJson = """{"keywords":["egx30"],"field":"name"}"""
        };
        var manualInclude = new FundCategoryOverride
        {
            FundId = 7,
            CategoryId = 20,
            Action = OverrideAction.Include,
            CreatedBy = "admin@meezan.app"
        };

        var categoryRepo = new FakeFundCategoryRepository(new[] { catEgx30 });
        var overrideRepo = new FakeFundCategoryOverrideRepository(new[] { manualInclude });
        var fund = new Fund { Id = 7, NameEn = "Cash Fund", Type = FundType.MoneyMarket };

        var sut = new FundAutoCategorySynchronizer(NullLogger<FundAutoCategorySynchronizer>.Instance);
        await sut.AutoDeriveCategoriesAsync(fund, categoryRepo, overrideRepo, CancellationToken.None);

        Assert.Empty(overrideRepo.Deleted);
        Assert.Empty(overrideRepo.Added);
    }

    private sealed class FakeFundCategoryRepository : IFundCategoryRepository
    {
        public List<FundCategory> Categories { get; }
        public List<FundCategory> Added { get; } = new();

        public FakeFundCategoryRepository(IEnumerable<FundCategory> seed)
            => Categories = seed.ToList();

        public Task<FundCategory?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
            => Task.FromResult(Categories.FirstOrDefault(c => c.Id == id));

        public Task<FundCategory?> GetBySlugAsync(string slug, CancellationToken cancellationToken = default)
            => Task.FromResult(Categories.FirstOrDefault(c => string.Equals(c.Slug, slug, StringComparison.OrdinalIgnoreCase)));

        public Task<List<FundCategory>> GetAllAsync(bool includeDeleted = false, CancellationToken cancellationToken = default)
            => Task.FromResult(includeDeleted ? Categories.ToList() : Categories.Where(c => !c.IsDeleted).ToList());

        public Task<List<FundCategory>> GetVisibleAsync(CancellationToken cancellationToken = default)
            => Task.FromResult(Categories.Where(c => c.IsVisible && !c.IsDeleted).ToList());

        public Task AddAsync(FundCategory category, CancellationToken cancellationToken = default)
        {
            Categories.Add(category);
            Added.Add(category);
            return Task.CompletedTask;
        }

        public void Update(FundCategory category) { }
        public void Delete(FundCategory category) => Categories.Remove(category);
    }

    private sealed class FakeFundCategoryOverrideRepository : IFundCategoryOverrideRepository
    {
        public List<FundCategoryOverride> Overrides { get; }
        public List<FundCategoryOverride> Added { get; } = new();
        public List<FundCategoryOverride> Deleted { get; } = new();

        public FakeFundCategoryOverrideRepository(IEnumerable<FundCategoryOverride> seed)
            => Overrides = seed.ToList();

        public Task<List<FundCategoryOverride>> GetByFundIdAsync(int fundId, CancellationToken cancellationToken = default)
            => Task.FromResult(Overrides.Where(o => o.FundId == fundId).ToList());

        public Task<List<FundCategoryOverride>> GetByCategoryIdAsync(int categoryId, CancellationToken cancellationToken = default)
            => Task.FromResult(Overrides.Where(o => o.CategoryId == categoryId).ToList());

        public Task<List<FundCategoryOverride>> GetAllAsync(CancellationToken cancellationToken = default)
            => Task.FromResult(Overrides.ToList());

        public Task<FundCategoryOverride?> GetAsync(int fundId, int categoryId, CancellationToken cancellationToken = default)
            => Task.FromResult(Overrides.FirstOrDefault(o => o.FundId == fundId && o.CategoryId == categoryId));

        public Task AddAsync(FundCategoryOverride @override, CancellationToken cancellationToken = default)
        {
            Overrides.Add(@override);
            Added.Add(@override);
            return Task.CompletedTask;
        }

        public void Update(FundCategoryOverride @override) { }

        public void Delete(FundCategoryOverride @override)
        {
            Overrides.Remove(@override);
            Deleted.Add(@override);
        }

        public Task ClearByFundIdAsync(int fundId, CancellationToken cancellationToken = default)
            => Task.CompletedTask;

        public Task ClearByCategoryIdAsync(int categoryId, CancellationToken cancellationToken = default)
            => Task.CompletedTask;
    }
}
