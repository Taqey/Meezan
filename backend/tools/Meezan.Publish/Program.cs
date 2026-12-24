using Meezan.Publish;
using Microsoft.Data.SqlClient;
using MongoDB.Driver;
using System.Text;

Console.OutputEncoding = Encoding.UTF8;
if (args.Contains("--help"))
{
    Console.WriteLine(PublishOptions.Help);
    return 0;
}

try
{
    await new Publisher(PublishOptions.Read(args, Environment.GetEnvironmentVariable)).RunAsync(Console.Out);
    return 0;
}
catch (Exception exception) when (exception is InvalidOperationException or ArgumentException or SqlException or MongoException or TimeoutException)
{
    // The driver's own text can carry the server's address or user name.
    Console.Error.WriteLine($"Stopped. {(exception is InvalidOperationException or ArgumentException ? exception.Message : exception.GetType().Name)}");
    return 1;
}
