namespace Meezan.Domain.Money.Rules;

/// <param name="OwedAfterPayout">Instalments that come after the payout month.</param>
public sealed record GameyaStatusResult(int Total, int Paid, int Left, DateOnly EndMonth, decimal OwedAfterPayout, bool PayoutReached);
