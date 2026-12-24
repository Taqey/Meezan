namespace Meezan.Domain.Services.Budget;

/// <param name="MonthlyReserve">What all commitments need in a month.</param>
/// <param name="Recorded">Essentials recorded before the running month, at most the last 90 days.</param>
/// <param name="RecordedDays">Days from the first of those records to the start of the running month.</param>
/// <param name="DaysWithRecords">On how many different days essentials were recorded.</param>
/// <param name="Told">What the user answered, without instalments.</param>
public sealed record UsualEssentialsInput(decimal UsualIncome, decimal MonthlyReserve, decimal Recorded, int RecordedDays, int DaysWithRecords, decimal? Told = null);
