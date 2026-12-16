using Meezan.Application.Common.Interfaces.Integrations;
using Meezan.Application.Common.Interfaces.Repositories.Funds;
using Meezan.Application.Features.Funds.Sync.Dtos;
using Microsoft.Extensions.DependencyInjection;

namespace Meezan.Infrastructure.Funds.Sync;

public sealed class FundCompareChartService : IFundCompareChartService
{
    private readonly IServiceProvider _services;

    public FundCompareChartService(IServiceProvider services) => _services = services;

    public async Task<FundCompareChartDto> GetFundCompareChartAsync(
        int fundId,
        string timeframe = "1Y",
        CancellationToken cancellationToken = default)
    {
        using var scope = _services.CreateScope();
        var fundRepo = scope.ServiceProvider.GetRequiredService<IFundRepository>();
        var priceRepo = scope.ServiceProvider.GetRequiredService<IFundPriceHistoryRepository>();
        var sndukClient = scope.ServiceProvider.GetRequiredService<ISndukFundClient>();

        var fund = await fundRepo.GetByIdAsync(fundId, cancellationToken);
        if (fund == null) throw new KeyNotFoundException($"الصندوق رقم {fundId} غير موجود");

        var perf = await sndukClient.GetFundPerformanceAsync(fund.SndukId, timeframe, cancellationToken);
        var srcData = perf?.Data ?? [];

        var myHistory = await priceRepo.GetByFundIdAsync(fund.Id, cancellationToken);
        var myMap = myHistory.ToDictionary(p => p.Date.ToString("yyyy-MM-dd"), p => p.Price);
        var srcMap = new Dictionary<string, decimal>();

        foreach (var pt in srcData)
        {
            if (DateTime.TryParse(pt.Date, out var d) && decimal.TryParse(pt.Price, out var pr) && pr > 0)
            {
                if (d.DayOfWeek != DayOfWeek.Friday && d.DayOfWeek != DayOfWeek.Saturday)
                {
                    srcMap[d.ToString("yyyy-MM-dd")] = pr;
                }
            }
        }

        var allDates = myMap.Keys.Concat(srcMap.Keys).Distinct().OrderBy(d => d).ToList();

        if (allDates.Count > 0 && timeframe != "ALL")
        {
            var lastDate = DateTime.Parse(allDates[^1]);
            DateTime startDate = timeframe switch
            {
                "1W" => lastDate.AddDays(-7),
                "1M" => lastDate.AddMonths(-1),
                "3M" => lastDate.AddMonths(-3),
                "6M" => lastDate.AddMonths(-6),
                "1Y" => lastDate.AddYears(-1),
                "3Y" => lastDate.AddYears(-3),
                _ => DateTime.MinValue
            };

            allDates = allDates.Where(d => DateTime.Parse(d) >= startDate).ToList();
        }

        var points = new List<FundCompareSeriesPointDto>();
        foreach (var date in allDates)
        {
            decimal? myVal = myMap.TryGetValue(date, out var mp) ? mp : null;
            decimal? srcVal = srcMap.TryGetValue(date, out var sp) ? sp : null;
            bool isMissing = !myVal.HasValue && srcVal.HasValue;
            bool isDiff = myVal.HasValue && srcVal.HasValue && Math.Abs(myVal.Value - srcVal.Value) >= 0.0001m;

            points.Add(new FundCompareSeriesPointDto(date, myVal, srcVal, isMissing, isDiff));
        }

        return new FundCompareChartDto(
            FundId: fund.Id,
            FundCode: fund.Code,
            FundNameAr: fund.NameAr,
            Currency: fund.Currency,
            Points: points);
    }
}
