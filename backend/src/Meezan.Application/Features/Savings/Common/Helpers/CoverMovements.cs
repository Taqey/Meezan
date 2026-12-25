using Meezan.Application.Common.Interfaces.Repositories;
using Meezan.Application.Features.Commitments.Common.Helpers;
using Meezan.Application.Features.Savings.Common.Dtos;
using Meezan.Domain.Entities.Money;
using Meezan.Domain.Enums.Money;
using Meezan.Domain.Services.MoneyFacts;
using Meezan.Domain.ValueObjects;

namespace Meezan.Application.Features.Savings.Common.Helpers;

/// <summary>Each returns null when the source is not the user's or does not hold enough.</summary>
public static class CoverMovements
{
    public static async Task<SavingsMovement?> FromEmergencyAsync(IUnitOfWork work, string userId, CoverBody body, DateOnly today, DateTime now, CancellationToken cancellationToken)
    {
        if (await work.Savings.GetEmergencyAsync(userId, cancellationToken) is not { } fund || fund.Amount < body.Amount) return null;
        fund.Change(-body.Amount, now);
        return SavingsMovement.Cover(fund, body.Amount, today, now);
    }

    public static async Task<SavingsMovement?> FromSavingsAsync(IUnitOfWork work, string userId, CoverBody body, DateOnly today, DateTime now, CancellationToken cancellationToken)
    {
        if (await work.GetSavingsAtPriceAsync(userId, body.SourceId!.Value, cancellationToken) is not { } account || account.Amount < body.Amount) return null;
        var grams = account.Change(-body.Amount, now);
        return SavingsMovement.Cover(account, body.Amount, today, now, grams);
    }

    /// <summary>Only what earlier months set aside: this month's part is still in the money in hand.</summary>
    public static async Task<SavingsMovement?> FromReserveAsync(IUnitOfWork work, MoneyPicture picture, string userId, CoverBody body, DateTime now, CancellationToken cancellationToken)
    {
        if (await work.Commitments.GetAsync(userId, body.SourceId!.Value, cancellationToken) is not { } commitment) return null;
        if (picture.Commitments.FirstOrDefault(c => c.Fact.Id == commitment.Id)?.ReservedSoFar is not { } reserved || reserved < body.Amount) return null;
        commitment.Edit(commitment.ToTerms() with { AlreadyReserved = reserved - body.Amount }, picture.Period.Start);
        return SavingsMovement.TakeReserve(commitment, body.Amount, picture.Facts.Today, now);
    }

    /// <summary>The debt is a commitment that starts next month, so this month asks nothing for it unless it is due before the month ends.</summary>
    public static SavingsMovement Borrow(IUnitOfWork work, string userId, CoverBody body, DateOnly monthStart, DateOnly today, DateTime now)
    {
        var terms = body.Debt?.ToTerms() ?? new CommitmentTerms(CommitmentType.Borrowed, null, body.Amount, 0, today.AddMonths(1), false, 1, 1, null, null, 0, null);
        var debt = Commitment.Create(userId, terms, monthStart.AddMonths(1), now);
        work.Commitments.Add(debt);
        return SavingsMovement.Borrow(debt, body.Amount, today, now);
    }
}
