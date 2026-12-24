using Meezan.Domain.Entities.Assistant;
using Meezan.Domain.Entities.Funds;
using Meezan.Domain.Entities.Indices;
using Meezan.Domain.Entities.Money;
using Meezan.Domain.Entities.Platform;
using Meezan.Domain.Entities.Shariah;
using Meezan.Domain.Entities.Stocks;
using Meezan.Domain.Entities.Users;
using Meezan.Infrastructure.Persistence.Sql.Conventions;
using Meezan.Infrastructure.Persistence.Sql.Identity;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using System.Reflection;

namespace Meezan.Infrastructure.Persistence.Sql;

public sealed class MeezanDbContext(DbContextOptions<MeezanDbContext> options) : IdentityDbContext<MeezanUser>(options)
{
    public const string MigrationsTable = "__MeezanMigrations";
    private const string ConfigurationsNamespace = "Meezan.Infrastructure.Persistence.Sql.Configurations";

    public DbSet<PersonalDetails> PersonalDetails => Set<PersonalDetails>();
    public DbSet<RefreshToken> RefreshTokens => Set<RefreshToken>();
    public DbSet<RecoveryCode> RecoveryCodes => Set<RecoveryCode>();

    public DbSet<Sector> Sectors => Set<Sector>();
    public DbSet<Stock> Stocks => Set<Stock>();
    public DbSet<StockQuote> StockQuotes => Set<StockQuote>();
    public DbSet<StockFundamentals> StockFundamentals => Set<StockFundamentals>();
    public DbSet<StockValuation> StockValuations => Set<StockValuation>();
    public DbSet<StockLevels> StockLevels => Set<StockLevels>();
    public DbSet<ShariahVerdict> ShariahVerdicts => Set<ShariahVerdict>();
    public DbSet<ShariahOpinion> ShariahOpinions => Set<ShariahOpinion>();
    public DbSet<MarketIndex> Indices => Set<MarketIndex>();
    public DbSet<IndexConstituent> IndexConstituents => Set<IndexConstituent>();
    public DbSet<AssetManager> AssetManagers => Set<AssetManager>();
    public DbSet<Fund> Funds => Set<Fund>();
    public DbSet<FundPerformance> FundPerformance => Set<FundPerformance>();
    public DbSet<FundCategory> FundCategories => Set<FundCategory>();
    public DbSet<FundCategoryAssignment> FundCategoryAssignments => Set<FundCategoryAssignment>();
    public DbSet<GoldQuote> GoldQuotes => Set<GoldQuote>();

    public DbSet<MoneySetup> MoneySetups => Set<MoneySetup>();
    public DbSet<IncomeSource> IncomeSources => Set<IncomeSource>();
    public DbSet<Period> Periods => Set<Period>();
    public DbSet<Payment> Payments => Set<Payment>();
    public DbSet<ExpenseCategory> ExpenseCategories => Set<ExpenseCategory>();
    public DbSet<Expense> Expenses => Set<Expense>();
    public DbSet<Commitment> Commitments => Set<Commitment>();
    public DbSet<CommitmentPayment> CommitmentPayments => Set<CommitmentPayment>();
    public DbSet<SavingsAccount> SavingsAccounts => Set<SavingsAccount>();
    public DbSet<EmergencyAccount> EmergencyAccounts => Set<EmergencyAccount>();
    public DbSet<SavingsMovement> SavingsMovements => Set<SavingsMovement>();
    public DbSet<Holding> Holdings => Set<Holding>();
    public DbSet<PortfolioPick> PortfolioPicks => Set<PortfolioPick>();

    public DbSet<Assessment> Assessments => Set<Assessment>();
    public DbSet<SavedDecision> SavedDecisions => Set<SavedDecision>();
    public DbSet<Assumption> Assumptions => Set<Assumption>();

    public DbSet<UserSettings> UserSettings => Set<UserSettings>();
    public DbSet<Favourite> Favourites => Set<Favourite>();
    public DbSet<Alert> Alerts => Set<Alert>();
    public DbSet<DeviceToken> DeviceTokens => Set<DeviceToken>();
    public DbSet<LessonProgress> LessonProgress => Set<LessonProgress>();
    public DbSet<SupportMessage> SupportMessages => Set<SupportMessage>();
    public DbSet<LegalDocument> LegalDocuments => Set<LegalDocument>();
    public DbSet<LegalAcceptance> LegalAcceptances => Set<LegalAcceptance>();
    public DbSet<SystemSetting> SystemSettings => Set<SystemSetting>();
    public DbSet<JobSetting> JobSettings => Set<JobSetting>();
    public DbSet<OutboxMessage> OutboxMessages => Set<OutboxMessage>();

    protected override void ConfigureConventions(ModelConfigurationBuilder configurationBuilder)
    {
        configurationBuilder.Properties<decimal>().HavePrecision(18, 2);
        configurationBuilder.Properties<DateTime>().HaveConversion<UtcDateTimeConverter>().HavePrecision(3);
        foreach (var type in WireEnums.All)
        {
            configurationBuilder.Properties(type).HaveConversion(typeof(WireEnumConverter<>).MakeGenericType(type)).HaveMaxLength(WireEnums.MaxLength);
        }
    }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);
        NameIdentityTables(builder);
        ApplyConfigurations(builder);
        WireEnums.AddCheckConstraints(builder);
    }

    private static void NameIdentityTables(ModelBuilder builder)
    {
        builder.Entity<IdentityRole>().ToTable("Roles", SqlSchemas.Identity);
        builder.Entity<IdentityUserRole<string>>().ToTable("UserRoles", SqlSchemas.Identity);
        builder.Entity<IdentityUserClaim<string>>().ToTable("UserClaims", SqlSchemas.Identity);
        builder.Entity<IdentityUserLogin<string>>().ToTable("UserLogins", SqlSchemas.Identity);
        builder.Entity<IdentityUserToken<string>>().ToTable("UserTokens", SqlSchemas.Identity);
        builder.Entity<IdentityRoleClaim<string>>().ToTable("RoleClaims", SqlSchemas.Identity);
    }

    /// <summary>Finds the configurations by namespace. See <see cref="NewModel"/> for why they take an argument.</summary>
    private static void ApplyConfigurations(ModelBuilder builder)
    {
        var apply = typeof(ModelBuilder).GetMethod(nameof(ModelBuilder.ApplyConfiguration))!;
        foreach (var type in typeof(MeezanDbContext).Assembly.GetTypes().Where(t => t is { IsClass: true, IsAbstract: false } && t.Namespace?.StartsWith(ConfigurationsNamespace, StringComparison.Ordinal) == true))
        {
            var contract = type.GetInterfaces().SingleOrDefault(i => i.IsGenericType && i.GetGenericTypeDefinition() == typeof(IEntityTypeConfiguration<>));
            if (contract is null) continue;
            var configuration = Activator.CreateInstance(type, BindingFlags.Instance | BindingFlags.NonPublic, null, [new NewModel()], null);
            apply.MakeGenericMethod(contract.GenericTypeArguments[0]).Invoke(builder, [configuration]);
        }
    }
}
