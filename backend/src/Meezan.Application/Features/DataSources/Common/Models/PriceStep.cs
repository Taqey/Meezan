namespace Meezan.Application.Features.DataSources.Common.Models;

/// <summary>Where the ratio between two histories changes. Worked out from prices, never an announcement.</summary>
/// <param name="Day">The first day at the new level.</param>
/// <param name="Ratio">What the older prices were multiplied by: 0.5 for one free share for each share held.</param>
/// <param name="IsApproximate">Some days around it could not be compared, so the real day may be a little earlier.</param>
public sealed record PriceStep(DateOnly Day, decimal Ratio, bool IsApproximate);
