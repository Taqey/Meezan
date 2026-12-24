namespace Meezan.Application.Features.Dashboard.Queries.GetHome;

/// <summary>Reserved, the emergency amount and what is left add up to the money in hand.</summary>
/// <param name="Tasks">The commitments of the month in the order to do them.</param>
/// <param name="Reserved">Still in hand for them: not paid yet, or set aside.</param>
/// <param name="Left">For the month. Negative when the commitments need more than what is there.</param>
/// <param name="Emergency">Omitted when the fund is full and nothing moved this month.</param>
/// <param name="ToCover">What spending took from it.</param>
/// <param name="IsOverHalf">The commitments take more than half of the income.</param>
public sealed record MoneyDivisionDto(
    IReadOnlyList<MonthTaskDto> Tasks,
    decimal Reserved,
    decimal Left,
    EmergencyPartDto? Emergency = null,
    decimal? ToCover = null,
    bool? IsFundFull = null,
    bool? IsOverHalf = null);
