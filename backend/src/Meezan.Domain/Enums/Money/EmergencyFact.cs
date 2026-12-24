namespace Meezan.Domain.Enums.Money;

/// <summary>Why the emergency part of this month is what it is, from the starting percentage to what changed it.</summary>
public enum EmergencyFact { UnderMonth, UnderThird, UnderTwoThirds, NearlyFull, Irregular, HeavyReserve, VeryHeavyReserve, OverHalfReserve, CostlyDebt, Tight, WaitsForMore, Spent, Taken }
