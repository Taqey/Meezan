using Meezan.Seed;
using Meezan.Seed.Market;
using System.Text;

Console.OutputEncoding = Encoding.UTF8;
if (args.Contains("--help"))
{
    Console.WriteLine("dotnet run --project backend/tools/Meezan.Seed -- [--reset] [--data <folder with the downloaded market JSON>]");
    Console.WriteLine("  --fill-stock-history   fetch the missing daily closes of shares (about half an hour, needs the local API running) and save them");
    Console.WriteLine("  --save-stock-history   write the stored closes of shares to Data/stock-history.json");
    return 0;
}

try
{
    if (args.Contains("--fill-stock-history"))
    {
        await new StockHistoryFiller(SeedOptions.Parse(args)).RunAsync();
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
