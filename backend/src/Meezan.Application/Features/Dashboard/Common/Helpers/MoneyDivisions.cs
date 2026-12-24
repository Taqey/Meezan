using Meezan.Application.Features.Commitments.Common.Helpers;
using Meezan.Application.Features.Dashboard.Queries.GetHome;
using Meezan.Domain.Enums.Money;
using Meezan.Domain.Services.Commitments;
using Meezan.Domain.Services.MoneyFacts;

namespace Meezan.Application.Features.Dashboard.Common.Helpers;

public static class MoneyDivisions
{
    /// <summary>Nothing is divided before there is money.</summary>
    public static MoneyDivisionDto? Of(MoneyPicture picture)
    {
        if (picture.Income <= 0 && picture.InHand <= 0) return null;
        var (reserved, _, left, toCover) = picture.Division;
        return new(
            [.. picture.Tasks(CommitmentNames.Of).Select(ToDto)],
            reserved,
            left,
            EmergencyOf(picture),
            toCover > 0 ? toCover : null,
            picture.IsFundFull ? true : null,
            picture.IsOverHalf ? true : null);
    }

    private static EmergencyPartDto? EmergencyOf(MoneyPicture picture)
    {
        var nothingToSay = picture.Income <= 0 || picture.IsFundFull || picture.IsClosed;
        if (nothingToSay && picture.MovedToEmergency == 0) return null;
        return new(
            picture.Division.Emergency,
            picture.MovedToEmergency,
            picture.Transfer.Percent,
            picture.EmergencyFacts,
            picture.Movements.Where(m => m.Kind == SavingsMovementKind.Transfer).MaxBy(m => m.Id)?.Id,
            picture.TakenFromEmergency > 0 ? picture.TakenFromEmergency : null);
    }

    private static MonthTaskDto ToDto(MonthTask task) =>
        new(task.CommitmentId, task.Kind, task.Type, task.Name, task.Amount, task.DueOn, task.DueDayKnown, task.IsOverdue, task.IsDone, task.Total, (decimal?)task.Rate);
}
