using Meezan.Application.Common;
using Meezan.Application.Features.DataSources.Common.Models;
using Meezan.Domain.Entities.Platform;
using Meezan.Domain.Services.Gold;
using System.Globalization;

namespace Meezan.Application.Features.DataSources.Common.Helpers;

/// <summary>Decides whether a price can be believed. Whatever fails leaves the last good price where it is.</summary>
public static class GoldCheck
{
    public const decimal WidestSpread = 0.03m;
    public const decimal KaratTolerance = 0.005m;
    public const decimal MostBelowWorld = -0.02m;
    public const decimal MostAboveWorld = 0.08m;
    public const decimal BiggestJump = 0.10m;
    public const decimal WorthALook = 0.03m;

    /// <summary>An older price says nothing about today's.</summary>
    private const int DaysToCompare = 3;
    private static readonly TimeSpan ClockSlack = TimeSpan.FromMinutes(10);

    /// <summary>Null when everything holds.</summary>
    public static string? Problem(SourceGold page, GoldQuote? last, DateTime utcNow)
    {
        if (page.AtUtc > utcNow + ClockSlack) return $"its time, {Moment(page.AtUtc)}, has not come yet.";
        if (page.Buy <= 0 || page.Sell <= page.Buy) return $"sell {Text(page.Sell)} is not above buy {Text(page.Buy)}.";
        if ((page.Sell - page.Buy) / page.Sell > WidestSpread) return $"sell {Text(page.Sell)} and buy {Text(page.Buy)} are too far apart.";
        foreach (var other in page.Others)
        {
            if (IsOff(other.Sell, GoldPrices.Of(page.Sell, other.Karat)) || IsOff(other.Buy, GoldPrices.Of(page.Buy, other.Karat))) return $"karat {other.Karat} at {Text(other.Sell)} and {Text(other.Buy)} does not follow from 21 at {Text(page.Sell)} and {Text(page.Buy)}.";
        }

        if (IsOff(page.PoundSell, page.Sell * GoldPrices.PoundGrams) || IsOff(page.PoundBuy, page.Buy * GoldPrices.PoundGrams)) return $"the gold pound at {Text(page.PoundSell)} is not 8 grams of 21 at {Text(page.Sell)}.";
        var world = page.Sell - page.AboveWorld;
        if (world <= 0 || page.AboveWorld / world is < MostBelowWorld or > MostAboveWorld) return $"sell {Text(page.Sell)} is too far from the world price, {Text(world)}.";
        return Jump(page, last) is { } jump && Math.Abs(jump) > BiggestJump ? $"{Text(page.Sell)} is {jump:P1} away from {Text(last!.PricePerGram)} of {last.PricedOn:yyyy-MM-dd}." : null;
    }

    /// <summary>Null when the last price is too old to compare with.</summary>
    public static decimal? Jump(SourceGold page, GoldQuote? last) =>
        last is not null && CairoTime.DayOf(page.AtUtc).DayNumber - last.PricedOn.DayNumber <= DaysToCompare ? page.Sell / last.PricePerGram - 1 : null;

    private static bool IsOff(decimal given, decimal expected) => Math.Abs(given / expected - 1) > KaratTolerance;

    private static string Text(decimal value) => value.ToString("0.##", CultureInfo.InvariantCulture);

    private static string Moment(DateTime utc) => CairoTime.At(utc).ToString("yyyy-MM-dd HH:mm", CultureInfo.InvariantCulture);
}
