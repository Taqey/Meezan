using Meezan.Application.Features.Commitments.Common.Helpers;
using Meezan.Application.Features.Dashboard.Common.Dtos;
using Meezan.Application.Features.Users.Common.Dtos;
using Meezan.Domain.Services.MoneyFacts;

namespace Meezan.Application.Features.Dashboard.Common.Helpers;

/// <summary>Only two things are worth a notice: a payment is near, and extras have passed their limit.</summary>
public static class MoneyNotices
{
    private const int NearDays = 3;

    /// <summary>What the user sees: money notices of the kinds they left on, then alerts.</summary>
    public static IReadOnlyList<NoticeDto> All(MoneyPicture picture, UserSettingsDto? settings, IEnumerable<NoticeDto> alerts) =>
        [.. Of(picture).Where(n => settings is null || IsWanted(n.Code, settings)), .. alerts];

    private static bool IsWanted(NoticeCode code, UserSettingsDto settings) => code switch
    {
        NoticeCode.DueSoon => settings.NotifyDueDates,
        NoticeCode.ExtrasOverLimit => settings.NotifyOverspend,
        _ => true,
    };

    public static IReadOnlyList<NoticeDto> Of(MoneyPicture picture)
    {
        if (!picture.IsReady) return [];

        var notices = new List<NoticeDto>();
        foreach (var commitment in picture.Commitments.Where(c => !c.IsPaid && !c.IsFinished && c.Fact.DueDayKnown && c.MonthlyReserve > 0))
        {
            var days = commitment.Fact.NextDue.DayNumber - picture.Facts.Today.DayNumber;
            if (days <= NearDays) notices.Add(new(NoticeCode.DueSoon, NoticeLink.Commitments, CommitmentNames.Of(commitment.Fact), commitment.Fact.Amount, days, commitment.Fact.NextDue));
        }

        var over = picture.ExtrasSpent - picture.Limits.ExtrasLimit;
        if (picture.Income > 0 && over > 0) notices.Add(new(NoticeCode.ExtrasOverLimit, NoticeLink.Home, Amount: over));
        return notices;
    }
}
