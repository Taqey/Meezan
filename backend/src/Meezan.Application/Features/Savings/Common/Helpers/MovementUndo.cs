using Meezan.Application.Common.Interfaces.Repositories;
using Meezan.Application.Features.Commitments.Common.Helpers;
using Meezan.Domain.Entities.Money;
using Meezan.Domain.Enums.Money;

namespace Meezan.Application.Features.Savings.Common.Helpers;

public static class MovementUndo
{
    /// <summary>False when the money is no longer there, the debt was partly paid, or the movement belongs to a payment.</summary>
    public static async Task<bool> TryAsync(IUnitOfWork work, SavingsMovement movement, DateOnly monthStart, DateTime now, CancellationToken cancellationToken)
    {
        if (movement.Kind == SavingsMovementKind.PaymentShare) return false;
        if (movement.SavingsAccount is { } account)
        {
            if (account.Amount < movement.SavingsChange) return false;
            account.Change(-movement.SavingsChange, now);
        }

        if (movement.Commitment is { } commitment)
        {
            if (movement.Kind == SavingsMovementKind.Borrow && await work.Commitments.GetLatestPaymentAsync(commitment.UserId, commitment.Id, CommitmentPaymentKind.Paid, cancellationToken) is not null) return false;
            UndoOn(work, commitment, movement, monthStart);
        }

        work.Savings.Remove(movement);
        return true;
    }

    private static void UndoOn(IUnitOfWork work, Commitment commitment, SavingsMovement movement, DateOnly monthStart)
    {
        switch (movement.Kind)
        {
            case SavingsMovementKind.Payout:
                commitment.UndoPayout();
                break;
            case SavingsMovementKind.Borrow:
                work.Commitments.Delete(commitment);
                break;
            default:
                commitment.Edit(commitment.ToTerms() with { AlreadyReserved = commitment.AlreadyReserved + movement.InHandChange }, monthStart);
                break;
        }
    }
}
