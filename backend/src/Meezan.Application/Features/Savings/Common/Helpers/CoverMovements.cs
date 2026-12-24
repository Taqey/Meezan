using Meezan.Application.Common.Interfaces.Repositories;
using Meezan.Application.Features.Commitments.Common.Helpers;
using Meezan.Application.Features.Savings.Common.Dtos;
using Meezan.Domain.Entities.Money;
using Meezan.Domain.Enums.Money;
using Meezan.Domain.Services.MoneyFacts;

namespace Meezan.Application.Features.Savings.Common.Helpers;

/// <summary>Each returns null when the source is not the user's or does not hold enough.</summary>
public static class CoverMovements
{
    public static async Task<SavingsMovement?> FromSavingsAsync(IUnitOfWork work, string userId, CoverBody body, DateOnly today, DateTime now, CancellationToken cancellationToken)
    {
        if (await work.Savings.GetAsync(userId, body.SourceId!.Value, cancellationToken) is not { } account || account.Amount < body.Amount) return null;
        account.Change(-body.Amount, now);
        return SavingsMovement.Cover(account, body.Amount, today, now);
    }

    /// <summary>Only what earlier months set aside: this month's part is still in the money in hand.</summary>
    public static async Task<SavingsMovement?> FromReserveAsync(IUnitOfWork work, MoneyPicture picture, string userId, CoverBody body, DateTime now, CancellationToken cancellationToken)
    {
        if (await work.Commitments.GetAsync(userId, body.SourceId!.Value, cancellationToken) is not { } commitment) return null;
        if (picture.Commitments.FirstOrDefault(c => c.Fact.Id == commitment.Id)?.ReservedSoFar is not { } reserved || reserved < body.Amount) return null;
        commitment.Edit(commitment.ToTerms() with { AlreadyReserved = reserved - body.Amount }, picture.Period.Start);
        return SavingsMovement.TakeReserve(commitment, body.Amount, picture.Facts.Today, now);
    }

    /// <summary>The debt is recorded as one payment next month; the user can change it.</summary>
    public static SavingsMovement Borrow(IUnitOfWork work, string userId, decimal amount, DateOnly monthStart, DateOnly today, DateTime now)
    {
        var debt = Commitment.Create(userId, new(CommitmentType.Borrowed, null, amount, 0, today.AddMonths(1), false, 1, 1, null, null, 0, null), monthStart, now);
        work.Commitments.Add(debt);
        return SavingsMovement.Borrow(debt, amount, today, now);
    }
}
