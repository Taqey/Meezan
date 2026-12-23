namespace Meezan.Application.V1.Contracts.Money;

/// <summary>The days a salary usually arrives.</summary>
public sealed record PaydayDto(int FromDay, int ToDay);
