namespace Meezan.Application.Common.Models;

/// <summary>The balance after the write, so the client never re-reads home just to show it.</summary>
public sealed record MoneyWriteResultDto(
    decimal InHand,
    long? Id = null,
    LimitWarningDto? Warning = null);
