using Meezan.Application.Common.Events;
using Meezan.Domain.Entities.Platform;
using System.Text.Json;

namespace Meezan.Infrastructure.Outbox;

/// <summary>Stored names are fixed here, so renaming a class never breaks waiting messages.</summary>
internal static class OutboxSerializer
{
    private static readonly Dictionary<string, Type> Types = new()
    {
        ["cache.tags-changed"] = typeof(CacheTagsChanged),
        ["prices.recorded"] = typeof(PricesRecorded),
        ["prices.replaced"] = typeof(PricesReplaced),
        ["stocks.events-recorded"] = typeof(StockEventsRecorded),
        ["shariah.report-changed"] = typeof(ShariahReportChanged),
        ["fund.description-changed"] = typeof(FundDescriptionChanged),
        ["fund.details-fetched"] = typeof(FundDetailsFetched),
        ["funds.found"] = typeof(FundsFound),
        ["lesson.saved"] = typeof(LessonSaved),
        ["lesson.deleted"] = typeof(LessonDeleted),
        ["sync.run-recorded"] = typeof(SyncRunRecorded),
        ["audit.recorded"] = typeof(AuditRecorded)
    };

    public static OutboxMessage ToMessage(OutboxEvent message, DateTime now)
    {
        var type = message.GetType();
        var name = Types.SingleOrDefault(x => x.Value == type).Key ?? throw new NotSupportedException($"{type.Name} has no stored name.");
        return OutboxMessage.Create(name, JsonSerializer.Serialize(message, type), now);
    }

    public static OutboxEvent Read(string type, string payload) =>
        Types.TryGetValue(type, out var target)
            ? (OutboxEvent)JsonSerializer.Deserialize(payload, target)!
            : throw new NotSupportedException($"Unknown message type '{type}'.");
}
