using Meezan.Domain.Common;

namespace Meezan.Domain.Services.Gold;

/// <summary>Only 21 karat is stored. The market prices the others by their share of 24, so they follow from it.</summary>
public static class GoldPrices
{
    public const byte Base = 21;
    public const int PoundGrams = 8;

    public static IReadOnlyList<byte> Karats { get; } = [24, 22, 21, 18, 14];

    public static decimal Of(decimal price21, int karat) => price21 * karat / Base;

    public static decimal Value(decimal grams, int karat, decimal price21) => Rounding.Money(grams * price21 * karat / Base);
}
