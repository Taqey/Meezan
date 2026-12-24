namespace Meezan.Application.Features.Dashboard.Queries.GetHome;

/// <summary>Reserved, the emergency amount and what is left add up to the money in hand.</summary>
/// <param name="Reserved">This month's part of every commitment that is not paid yet.</param>
/// <param name="Left">For the month. Negative when the commitments need more than what is there.</param>
/// <param name="Emergency">Omitted when the fund is full and nothing moved this month.</param>
/// <param name="ToCover">What spending took from it.</param>
public sealed record MoneyDivisionDto(decimal Reserved, decimal Left, EmergencyPartDto? Emergency = null, decimal? ToCover = null);
