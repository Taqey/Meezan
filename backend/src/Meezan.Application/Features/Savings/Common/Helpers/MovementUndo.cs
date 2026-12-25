using Meezan.Application.Common.Interfaces.Repositories;
using Meezan.Application.Common.Money;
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
        var fund = movement.EmergencyChange != 0 ? await work.Savings.GetEmergencyAccountAsync(movement.UserId, now, cancellationToken) : null;
        if (fund?.Amount < movement.EmergencyChange || movement.SavingsAccount?.Amount < movement.SavingsChange) return false;

        if (movement.Commitment is { } commitment)
        {
            if (movement.Kind == SavingsMovementKind.Borrow && await work.Commitments.GetLatestPaymentAsync(commitment.UserId, commitment.Id, CommitmentPaymentKind.Paid, cancellationToken) is not null) return false;
            await UndoOnAsync(work, commitment, movement, monthStart, cancellationToken);
        }
        fund?.Change(-movement.EmergencyChange, now);
        movement.SavingsAccount?.Undo(movement.SavingsChange, movement.GramsChange, now);

        work.Savings.Remove(movement);
        return true;
    }

    private static async Task UndoOnAsync(IUnitOfWork work, Commitment commitment, SavingsMovement movement, DateOnly monthStart, CancellationToken cancellationToken)
    {
        switch (movement.Kind)
        {
            case SavingsMovementKind.Payout:
                commitment.UndoPayout();
                break;
            case SavingsMovementKind.Borrow:
                foreach (var share in await work.Commitments.GetSharesAsync(commitment.UserId, commitment.Id, cancellationToken)) work.Commitments.Remove(share);
                work.Commitments.Delete(commitment);
                break;
            default:
                commitment.Edit(commitment.ToTerms() with { AlreadyReserved = commitment.AlreadyReserved + movement.InHandChange }, monthStart);
                break;
        }
    }
}
