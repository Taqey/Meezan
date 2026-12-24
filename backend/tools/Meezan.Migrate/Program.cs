using System.Text;
using Meezan.Migrate;

Console.OutputEncoding = Encoding.UTF8;
if (args.Contains("--help"))
{
    Console.WriteLine(MigrateOptions.Help);
    return 0;
}

try
{
    var report = await new Migration(MigrateOptions.Read(args, Environment.GetEnvironmentVariable)).RunAsync();
    report.Print(Console.Out);
    return 0;
}
catch (Exception exception) when (exception is InvalidOperationException or ArgumentException or Microsoft.Data.SqlClient.SqlException or MongoDB.Driver.MongoException)
{
    Console.Error.WriteLine($"Nothing was moved. {exception.Message}");
    return 1;
}
