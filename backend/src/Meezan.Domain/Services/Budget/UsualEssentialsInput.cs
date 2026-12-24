namespace Meezan.Domain.Services.Budget;

/// <param name="MonthlyReserve">What all commitments need in a month.</param>
/// <param name="Recorded">Essentials recorded before the running month, at most the last 90 days.</param>
/// <param name="RecordedDays">Days from the first of those records to the start of the running month.</param>
/// <param name="DaysWithRecords">On how many different days something was recorded.</param>
/// <param name="Told">Only accounts moved from the old site told us this.</param>
public sealed record UsualEssentialsInput(decimal UsualIncome, decimal MonthlyReserve, decimal Recorded, int RecordedDays, int DaysWithRecords, decimal? Told = null);
