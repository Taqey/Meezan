using Meezan.Seed;
using Meezan.Seed.Market;
using System.Text;

Console.OutputEncoding = Encoding.UTF8;
if (args.Contains("--help"))
{
    Console.WriteLine("dotnet run --project backend/tools/Meezan.Seed -- [--reset | --added-funds] [--data <folder with the downloaded market JSON>]");
    Console.WriteLine("  --fill-stock-history   fetch the missing daily closes of shares and replace corrected histories (about 45 minutes, needs the local API running) and save them");
    Console.WriteLine("  --fill-index-history   the same for the indices (a minute)");
    Console.WriteLine("  --fill-fund-prices     add the unit prices of November and December 2026 from fund-prices-gap.json (seconds)");
    Console.WriteLine("  --save-stock-history   write the stored closes, dividends and splits of shares to Data/");
    return 0;
}

try
{
    if (args.Contains("--fill-fund-prices"))
    {
        await new FundPriceFiller(SeedOptions.Parse(args)).RunAsync();
        return 0;
    }

    if (args.Contains("--fill-stock-history"))
    {
        await new StockHistoryFiller(SeedOptions.Parse(args)).RunAsync(indices: false);
        return 0;
    }

    if (args.Contains("--fill-index-history"))
    {
        await new StockHistoryFiller(SeedOptions.Parse(args)).RunAsync(indices: true);
        return 0;
    }

    if (args.Contains("--save-stock-history"))
    {
        await new StockHistoryFiller(SeedOptions.Parse(args)).SaveAsync();
        return 0;
    }

    await new Seeder(SeedOptions.Parse(args)).RunAsync();
    return 0;
}
catch (Exception exception) when (exception is InvalidOperationException or IOException or ArgumentException)
{
    Console.Error.WriteLine(exception.Message);
    return 1;
}
