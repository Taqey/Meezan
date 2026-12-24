using Meezan.Application.Common.Events;
using Meezan.Application.Common.Interfaces.Repositories;
using Meezan.Application.Common.Interfaces.Security;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Meezan.Application.Common.Admin;

/// <summary>What every admin or sync write leaves behind: an audit record and the exact cache tags, both saved with the rows.</summary>
public static class AdminWrites
{
    /// <summary>Who changed it when a job did, not a person.</summary>
    public const string System = "system";

    private static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web)
    {
        Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
        Converters = { new JsonStringEnumConverter(JsonNamingPolicy.CamelCase) }
    };

    public static void RecordChange(this IUnitOfWork work, ICurrentUser user, DateTime now, string entity, string entityId, object? before, object? after, params string[] tags)
    {
        work.Enqueue(new AuditRecorded(entity, entityId, user.UserId ?? System, ToJson(before), ToJson(after), now));
        if (tags.Length > 0) work.Enqueue(new CacheTagsChanged(tags));
    }

    private static string? ToJson(object? value) => value is null ? null : JsonSerializer.Serialize(value, Json);
}
