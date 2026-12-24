using Meezan.Seed;
using System.Text;

Console.OutputEncoding = Encoding.UTF8;
if (args.Contains("--help"))
{
    Console.WriteLine("dotnet run --project backend/tools/Meezan.Seed -- [--reset | --added-funds] [--data <folder with the downloaded market JSON>]");
    return 0;
}

try
{
    await new Seeder(SeedOptions.Parse(args)).RunAsync();
    return 0;
}
catch (Exception exception) when (exception is InvalidOperationException or IOException or ArgumentException)
{
    Console.Error.WriteLine(exception.Message);
    return 1;
}
