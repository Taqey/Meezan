using Meezan.Application.Common.Interfaces.Integrations;
using Meezan.Application.V1.Admin.Indices.Interfaces;
using Meezan.Application.V1.Admin.Jobs.Interfaces;
using Meezan.Application.V1.Admin.Shariah.Interfaces;
using Meezan.Application.V1.Admin.Shariah.ReadServices;
using Meezan.Application.V1.Admin.Sync.Interfaces;
using Meezan.Infrastructure.AdminV1.Files;
using Meezan.Infrastructure.AdminV1.Jobs;
using Meezan.Infrastructure.AdminV1.Sources;
using Meezan.Infrastructure.Funds.Clients;
using Meezan.Infrastructure.Integrations.Excel;
using Meezan.Infrastructure.Integrations.Scraping.Clients;
using Meezan.Infrastructure.Integrations.Shariah.Clients;
using Microsoft.Extensions.DependencyInjection;

namespace Meezan.Infrastructure.AdminV1;

public static class DependencyInjection
{
    private static readonly TimeSpan SourceTimeout = TimeSpan.FromSeconds(30);
    private static readonly SourcePace RobotsPace = new(TimeSpan.FromSeconds(5));

    /// <summary>Files, sources and jobs behind /api/v1/admin.</summary>
    /// <param name="jobsOn">False in Local: then nothing starts by itself, and starting a job by hand is refused.</param>
    public static IServiceCollection AddAdminV1(this IServiceCollection services, string filesFolder, bool jobsOn)
    {
        services.AddSingleton<IExcelParserService, ExcelParserService>();
        services.AddSingleton<IIndexFileReader, IndexFileReader>();
        var reports = new ReportFiles(Path.Combine(filesFolder, "shariah"));
        services.AddSingleton<IReportFiles>(reports);
        services.AddSingleton<IReportFileReadService>(reports);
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
        AddClient<TradingViewScanner>(services);
        AddClient<StartaPrices>(services);
        AddClient<MubasherScraperClient>(services);
        AddClient<SndukFundClient>(services);
        services.AddHttpClient<IShariahSourceClient, ShariahSourceClient>(http => http.Timeout = SourceTimeout).AddHttpMessageHandler<SourceGate>().AddHttpMessageHandler<RawImportHandler>();
        services.AddSingleton<IIndexSocket, TradingViewIndexSocket>();
        services.AddTransient<IQuoteSource, QuoteSource>();
        services.AddTransient<IAccountsSource, AccountsSource>();
        services.AddTransient<IIndexValueSource, IndexValueSource>();
        services.AddTransient<IFundSource, SndukFunds>();
        services.AddTransient<IPriceGaps, PriceGaps>();
        services.AddTransient<IShariahFeed, ShariahFeed>();
    }

    private static void AddClient<T>(IServiceCollection services) where T : class =>
        services.AddHttpClient<T>(http => http.Timeout = SourceTimeout).AddHttpMessageHandler<SourceGate>().AddHttpMessageHandler<RawImportHandler>();
}
