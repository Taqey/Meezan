using Meezan.Application.Features.Shariah.Queries.GetAdminShariah;
using Meezan.Domain.Enums.Shariah;
using System.Text.Json;

namespace Meezan.Infrastructure.Persistence.Sql.ReadServices.Admin.Shariah;

internal sealed class VerdictRow
{
    public string State { get; init; } = string.Empty;
    public string DecidedBy { get; init; } = "[]";
    public bool IsManual { get; init; }
    public bool HasBoard { get; init; }
    public bool? ActivityOk { get; init; }
    public string? ActivityAr { get; init; }
    public string? ActivityEn { get; init; }
    public decimal? ProhibitedIncomePct { get; init; }
    public decimal? InterestDebtPct { get; init; }
    public decimal? MusaffaRatePct { get; init; }
    public decimal? SpRatePct { get; init; }
    public decimal? AaoifiIncomePerShare { get; init; }
    public decimal? FaisalRatePct { get; init; }
    public DateTime? DecidedAt { get; init; }

    public AdminShariahDto ToDto(IReadOnlyList<AdminOpinionDto> opinions) => new(
        WireText.Parse<ShariahState>(State), JsonSerializer.Deserialize<List<string>>(DecidedBy)!, IsManual, HasBoard, ActivityOk, ActivityAr, ActivityEn, ProhibitedIncomePct, InterestDebtPct,
        MusaffaRatePct, SpRatePct, AaoifiIncomePerShare, FaisalRatePct, WireText.Utc(DecidedAt), opinions);
}
