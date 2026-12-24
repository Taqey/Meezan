using System.Net;
using System.Text.Json;

namespace Meezan.FunctionalTests.Support;

public sealed record ApiReply(HttpStatusCode Status, JsonElement Body, string Text)
{
    public JsonElement Data => Body.GetProperty("data");
    public string Message => Body.GetProperty("message").GetString()!;

    public ApiReply Expect(HttpStatusCode status)
    {
        Assert.True(status == Status, $"Expected {(int)status}, got {(int)Status}: {Text}");
        return this;
    }

    public ApiReply Ok() => Expect(HttpStatusCode.OK);
}
