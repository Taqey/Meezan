namespace Meezan.Application.V1.Contracts.Money;

/// <summary>The balance after the write, so the client never re-reads home just to show it.</summary>
public sealed record MoneyWriteResultDto(
    decimal InHand,
    long? Id = null,
    LimitWarningDto? Warning = null);
