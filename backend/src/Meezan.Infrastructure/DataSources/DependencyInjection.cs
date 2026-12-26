using Meezan.Application.Common.Interfaces.DataSources;
using Meezan.Application.Common.Interfaces.Files;
using Meezan.Application.Common.Interfaces.Jobs;
using Meezan.Application.Common.Interfaces.ReadServices;
using Meezan.Infrastructure.BackgroundJobs;
using Meezan.Infrastructure.DataSources.Funds;
using Meezan.Infrastructure.DataSources.Gold;
using Meezan.Infrastructure.DataSources.Http;
using Meezan.Infrastructure.DataSources.Indices.History;
using Meezan.Infrastructure.DataSources.Indices.MemberFiles;
using Meezan.Infrastructure.DataSources.Indices.Values;
using Meezan.Infrastructure.DataSources.Shariah;
using Meezan.Infrastructure.DataSources.Stocks.Fundamentals;
using Meezan.Infrastructure.DataSources.Stocks.History;
using Meezan.Infrastructure.DataSources.Stocks.Page;
using Meezan.Infrastructure.DataSources.Stocks.Quotes;
using Meezan.Infrastructure.DataSources.Stocks.Quotes.Bulk;
using Meezan.Infrastructure.DataSources.Stocks.Quotes.Table;
using Meezan.Infrastructure.Files;
using Meezan.Infrastructure.Persistence.Mongo;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Meezan.Infrastructure.DataSources;

public static class DependencyInjection
{
    private static readonly TimeSpan SourceTimeout = TimeSpan.FromSeconds(30);
    private static readonly SourcePace RobotsPace = new(TimeSpan.FromSeconds(5));

    /// <summary>Files, sources and jobs behind /api/v1/admin.</summary>
    /// <param name="jobsOn">False in Local: then nothing starts by itself, and starting a job by hand is refused.</param>
    public static IServiceCollection AddDataSources(this IServiceCollection services, string filesFolder, bool jobsOn, IConfiguration? configuration = null)
    {
        services.AddSingleton<IIndexFileParser, IndexFileParser>();
        services.AddSingleton<IIndexFileReader, IndexFileReader>();
        var reports = new ReportFiles(Path.Combine(filesFolder, "shariah"));
        services.AddSingleton<IReportFiles>(reports);
        services.AddSingleton<IReportFileReadService>(reports);

        var r2 = configuration?.GetSection(R2Options.SectionName).Get<R2Options>() ?? new R2Options();
        if (r2.IsConfigured)
        {
            services.AddSingleton(r2);
            services.AddHttpClient<R2FinancialStatementStore>(http => http.Timeout = TimeSpan.FromMinutes(2));
            services.AddTransient<IFinancialStatementStore>(sp => sp.GetRequiredService<R2FinancialStatementStore>());
        }
        else
        {
            services.AddSingleton<IFinancialStatementStore>(sp => new FinancialStatementStore(Path.Combine(filesFolder, "statements"), sp.GetRequiredService<MeezanMongoContext>()));
        }

        AddSources(services);

        services.AddSingleton(new JobOptions(jobsOn));
        services.AddSingleton<IJobRunner, JobRunner>();
        if (jobsOn) services.AddHostedService<JobScheduler>();
        return services;
    }

    private static void AddSources(IServiceCollection services)
    {
        services.AddSingleton(RobotsPace);
        services.AddTransient<SourceGate>();
        services.AddTransient<RawImportHandler>();
        AddClient<MarketScanClient>(services);
        AddClient<StockQuoteTableSource>(services);
        AddClient<StockPageClient>(services);
        services.AddHttpClient<FundPageClient>(http => http.Timeout = SourceTimeout).AddHttpMessageHandler<SourceGate>(); // A page is 300 KB, so it is not kept.
        services.AddHttpClient<GoldPageClient>(http => http.Timeout = SourceTimeout).AddHttpMessageHandler<SourceGate>(); // Nor is this one, five times a day.
        AddClient<ShariahApiClient>(services);
        services.AddSingleton<IIndexValueSocket, IndexValueSocket>();
        services.AddTransient<IStockQuoteSource, StockQuoteSource>();
        services.AddTransient<StockHistoryClient>();
        services.AddTransient<IIndexHistorySource, IndexHistorySource>();
        services.AddTransient<IIndexPriceGaps, IndexPriceGaps>();
        services.AddTransient<IStockPriceGaps, StockPriceGaps>();
        services.AddTransient<IStockHistorySource, StockHistorySource>();
        services.AddTransient<IStockFundamentalsSource, StockFundamentalsSource>();
        services.AddTransient<IIndexValueSource, IndexValueSource>();
        services.AddTransient<IFundSource, FundSource>();
        services.AddTransient<IPriceGaps, PriceGaps>();
        services.AddTransient<IFoundFunds, FoundFunds>();
        services.AddTransient<IGoldSource, GoldSource>();
        services.AddTransient<IGoldHistory, GoldHistory>();
        services.AddTransient<IShariahSource, ShariahSource>();
    }

    private static void AddClient<T>(IServiceCollection services) where T : class =>
        services.AddHttpClient<T>(http => http.Timeout = SourceTimeout).AddHttpMessageHandler<SourceGate>().AddHttpMessageHandler<RawImportHandler>();
}
