using Meezan.Application.Common.Events;
using Meezan.Application.Common.Interfaces.DataSources;
using Meezan.Application.Common.Interfaces.Repositories;
using Meezan.Application.Common.Interfaces.Security;
using Meezan.Application.Common.Models;
using Meezan.Application.Features.DataSources.Commands.FillStockHistory;
using Meezan.Application.Features.DataSources.Common.Dtos;
using Meezan.Application.Features.DataSources.Common.Helpers;
using Meezan.Application.Features.DataSources.Common.Models;
using Meezan.Domain.Entities.Stocks;
using System.Reflection;

namespace Meezan.UnitTests.Application;

public sealed class FillStockHistoryTests
{
    private static readonly DateOnly LastDay = new(2026, 12, 23);

    [Fact]
    public async Task After_a_refusal_nothing_more_is_asked()
    {
        var source = new Answers(new() { ["AAA"] = Found(10), ["BBB"] = new(StockHistoryOutcome.Refused, [], "403"), ["CCC"] = Found(10) });
        var (reply, events) = await RunAsync(source);

        Assert.False(reply.IsSuccess);
        Assert.Equal(["AAA", "BBB"], source.Asked);
        Assert.Equal(["AAA"], events.OfType<PricesRecorded>().Select(x => x.Code));
        Assert.False(events.OfType<SyncRunRecorded>().Single().Succeeded);
    }

    [Fact]
    public async Task A_share_that_cannot_be_believed_is_left_out_and_named()
    {
        var (reply, events) = await RunAsync(new Answers(new() { ["AAA"] = Found(10), ["BBB"] = Found(1000), ["CCC"] = new(StockHistoryOutcome.Unknown, [], "no such share") }));

        Assert.True(reply.IsSuccess);
        Assert.Equal((1, 2), (reply.Data!.Updated, reply.Data.Skipped));
        Assert.Contains(reply.Data.Notes, x => x.StartsWith("BBB: left out"));
        Assert.Equal(["AAA"], events.OfType<PricesRecorded>().Select(x => x.Code));
    }

    private static SourceStockHistory Found(decimal price) => new(StockHistoryOutcome.Found, [new(LastDay.AddDays(-1), price), new(LastDay, price), new(LastDay.AddDays(1), price)]);

    private static async Task<(ApiResponse<SyncResultDto> Reply, List<OutboxEvent> Events)> RunAsync(Answers source)
    {
        var events = new List<OutboxEvent>();
        var stocks = new[] { "AAA", "BBB", "CCC" }.Select(x => new Stock { Ticker = x, OfficialNameAr = x, Quote = new() { Price = 10, AsOf = LastDay.ToDateTime(new(14, 0)), Source = "test" } }).ToList();
        var repository = Only<IStockRepository>((_, _) => Task.FromResult<IReadOnlyList<Stock>>(stocks));
        var work = Only<IUnitOfWork>((method, values) =>
        {
            if (method == nameof(IUnitOfWork.Enqueue)) events.Add((OutboxEvent)values![0]!);
            return method switch { "get_Stocks" => repository, nameof(IUnitOfWork.SaveChangesAsync) => Task.FromResult(1), _ => null };
        });
        var handler = new FillStockHistoryCommandHandler(work, source, new Nothing(), Only<ICurrentUser>((_, _) => null), new Clock());
        return (await handler.Handle(new FillStockHistoryCommand(), default), events);
    }

    private static T Only<T>(Func<string, object?[]?, object?> answer) where T : class
    {
        var proxy = DispatchProxy.Create<T, Proxy>();
        ((Proxy)(object)proxy).Answer = answer;
        return proxy;
    }

    public class Proxy : DispatchProxy
    {
        public Func<string, object?[]?, object?> Answer { get; set; } = (_, _) => null;

        protected override object? Invoke(MethodInfo? method, object?[]? values) => Answer(method!.Name, values);
    }

    private sealed class Answers(Dictionary<string, SourceStockHistory> known) : IStockHistorySource
    {
        public List<string> Asked { get; } = [];

        public Task<SourceStockHistory> GetAsync(string ticker, int years, CancellationToken cancellationToken = default)
        {
            Asked.Add(ticker);
            return Task.FromResult(known[ticker]);
        }
    }

    private sealed class Nothing : IStockPriceGaps
    {
        public Task<StockGapsResult> CompareAsync(string ticker, DateOnly from, IReadOnlyList<PricePoint> points, CancellationToken cancellationToken = default) => Task.FromResult(HistoryComparer.Compare([], points));
    }

    private sealed class Clock : TimeProvider
    {
        public override DateTimeOffset GetUtcNow() => new(2026, 12, 24, 10, 0, 0, TimeSpan.Zero);
    }
}
