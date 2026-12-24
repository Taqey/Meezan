namespace Meezan.Application.Features.DataSources.Common.Models;

/// <param name="Ratio">Price of the source ÷ ours, after the level of that time is taken out.</param>
public sealed record PriceDifference(DateOnly Day, decimal Ratio);
