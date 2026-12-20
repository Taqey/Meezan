using Meezan.Domain.Entities;
using Microsoft.Extensions.Logging;
using System.Text.Json;

namespace Meezan.Application.Common.Services.Shariah;

/// <summary>
/// Serializes, deserializes, and safely persists computed Halal Bourse verdict details onto compliance rows.
/// </summary>
public static class ShariahCriteriaSerializer
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        PropertyNameCaseInsensitive = true
    };

    public static string Serialize(VerdictResult r)
        => JsonSerializer.Serialize(
            new StoredDetails(r.PassedCount, r.TotalCount, r.ViaScholarsOnly, r.EffectiveRevenue, r.EffectiveDebt, r.MissingRatios, r.Criteria),
            JsonOptions);

    public static StoredDetails? Deserialize(string? json)
    {
        if (string.IsNullOrWhiteSpace(json)) return null;
        try { return JsonSerializer.Deserialize<StoredDetails>(json, JsonOptions); }
        catch { return null; }
    }

    public static bool TryApplyHalal(ShariahCompliance compliance, VerdictResult verdict, ILogger? logger = null)
    {
        try
        {
            string json = Serialize(verdict);
            bool changed = compliance.HalalStatus != verdict.Status
                || compliance.ViaScholarsOnly != verdict.ViaScholarsOnly
                || compliance.VerdictDetailsJson != json;
            compliance.HalalStatus = verdict.Status;
            compliance.ViaScholarsOnly = verdict.ViaScholarsOnly;
            compliance.VerdictDetailsJson = json;
            compliance.UpdatedAt = DateTime.UtcNow;
            return changed;
        }
        catch (Exception ex)
        {
            logger?.LogWarning(ex, "Halal verdict recompute failed for stock {StockId}; keeping previous stored value.", compliance.StockId);
            return false;
        }
    }
}
