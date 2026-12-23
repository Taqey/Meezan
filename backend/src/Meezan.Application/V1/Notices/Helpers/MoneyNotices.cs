using Meezan.Application.V1.Contracts.Account;
using Meezan.Application.V1.Money.Helpers;
using Meezan.Domain.Money.Rules.Facts;

namespace Meezan.Application.V1.Notices.Helpers;

/// <summary>Only three things are worth a notice: a payment is near, extras are nearly used up, and the month is ending or the salary is due.</summary>
public static class MoneyNotices
{
    private const int NearDays = 3;
    private const decimal NearLimit = 0.9m;

    public static IReadOnlyList<NoticeDto> Of(MoneyPicture picture)
    {
        if (!picture.IsReady) return [];

        var notices = new List<NoticeDto>();
        foreach (var commitment in picture.Commitments.Where(c => !c.IsPaid && !c.IsFinished && c.Fact.DueDayKnown && c.MonthlyReserve > 0))
        {
            var days = commitment.Fact.NextDue.DayNumber - picture.Facts.Today.DayNumber;
            if (days <= NearDays) notices.Add(new(NoticeCode.DueSoon, NoticeLink.Commitments, CommitmentNames.Of(commitment.Fact), commitment.Fact.Amount, days, commitment.Fact.NextDue));
        }

        var limit = picture.Limits.ExtrasLimit;
        if (picture.ExtrasSpent > 0 && picture.ExtrasSpent >= limit * NearLimit) notices.Add(new(NoticeCode.ExtrasNearLimit, NoticeLink.Home, Amount: limit - picture.ExtrasSpent));

        var period = picture.Period;
        if (period.PaydayWindow) notices.Add(new(NoticeCode.PaydayDue, NoticeLink.Home));
        else if (period.DaysLeft <= NearDays) notices.Add(new(picture.Facts.LastStart is null ? NoticeCode.MonthEnding : NoticeCode.PaydayNear, NoticeLink.Month, Days: period.DaysLeft, On: period.ExpectedEnd));
        return notices;
    }
}
