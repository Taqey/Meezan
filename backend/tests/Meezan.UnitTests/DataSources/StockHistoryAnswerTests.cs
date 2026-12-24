using Meezan.Application.Common.Models;
using Meezan.Application.Features.DataSources.Common.Models;
using Meezan.Infrastructure.DataSources.Http;
using Meezan.Infrastructure.DataSources.Stocks.History;

namespace Meezan.UnitTests.DataSources;

/// <summary>Answers recorded on 2026-12-24 for TWSA and for a name that does not exist, cut to a few days.</summary>
public sealed class StockHistoryAnswerTests
{
    private const string Loading = """{"m":"series_loading","p":["cs_history","s1","s1"],"t":1798122893,"t_ms":1798122893298}""";
    private const string Bars = """{"m":"timescale_update","p":["cs_history",{"s1":{"node":"n","s":[{"i":0,"v":[1763020800.0,1.22394722,1.46449176,1.22394722,1.46449176,7551382.72113993]},{"i":1,"v":[1763280000.0,1.46449176,1.60598854,1.46449176,1.60598854,482538.16192633]},{"i":271,"v":[1798012800.0,8.09,8.33,8.02,8.22,1194735.0]},{"i":272,"v":[1798099200.0,8.22,8.67,8.15,8.46,3508590.0]}],"ns":{"d":"","indexes":[]},"t":"s1"}},{"index":0,"zoffset":0}],"t":1798122893,"t_ms":1798122893298}""";
    private const string Completed = """{"m":"series_completed","p":["cs_history","s1","delayed_streaming_900","s1",{"rt_update_period":1,"data_completed":"end"}],"t":1798122893,"t_ms":1798122893298}""";
    private const string UnknownName = """{"m":"symbol_error","p":["cs_history","share","invalid symbol"],"t":1798122898,"t_ms":1798122898588}""";
    private const string AfterUnknownName = """{"m":"series_error","p":["cs_history","s1","s1","resolve error","n"],"t":1798122898,"t_ms":1798122898588}""";

    [Fact]
    public void The_closes_come_with_their_day_in_Egypt()
    {
        var answer = Read(Loading, Bars, Completed);

        Assert.Equal(StockHistoryOutcome.Found, answer!.Outcome);
        Assert.Equal([new(new(2025, 11, 13), 1.46449176m), new(new(2025, 11, 16), 1.60598854m), new(new(2026, 12, 23), 8.22m), new PricePoint(new(2026, 12, 24), 8.46m)], answer.Points);
    }

    [Fact]
    public void Bars_alone_are_not_a_whole_answer() => Assert.Null(Read(Loading, Bars));

    [Fact]
    public void A_name_the_source_does_not_know_is_not_a_refusal() => Assert.Equal(StockHistoryOutcome.Unknown, Read(Loading, UnknownName, AfterUnknownName)!.Outcome);

    [Theory]
    [InlineData("critical_error")]
    [InlineData("protocol_error")]
    [InlineData("series_error")]
    public void Any_other_error_is_a_refusal(string method) => Assert.Equal(StockHistoryOutcome.Refused, Read($$"""{"m":"{{method}}","p":["wrong data"]}""")!.Outcome);

    [Fact]
    public void One_answer_of_the_socket_may_hold_several_messages()
    {
        var raw = SocketFrames.Wrap(Loading) + SocketFrames.Wrap("~h~1") + SocketFrames.Wrap(Completed);

        Assert.Equal([Loading, "~h~1", Completed], SocketFrames.Unwrap(raw));
        Assert.True(SocketFrames.IsHeartbeat("~h~1"));
        Assert.Equal([Loading], SocketFrames.Unwrap(SocketFrames.Wrap(Loading) + "~m~99~m~cut"));
    }

    private static SourceStockHistory? Read(params string[] messages)
    {
        var answer = new StockHistoryAnswer();
        foreach (var message in messages) answer.Read(message);
        return answer.Result;
    }
}
