using FluentValidation;
using Meezan.Application.Common.Text;
using Meezan.Application.Common.Validation;
using Meezan.Application.Features.Savings.Common.Dtos;
using Meezan.Application.Features.Savings.Common.Helpers;
using Meezan.Domain.Enums.Money;
using Meezan.Domain.Services.Gold;

namespace Meezan.Application.Features.Savings.Common.Validation;

public sealed class SavingsBodyValidator : AbstractValidator<SavingsBody>
{
    private const decimal MostGrams = 100_000;

    public SavingsBodyValidator()
    {
        RuleFor(x => x.Kind).IsInEnum().WithMessage(_ => Messages.InvalidRequest);
        RuleFor(x => x.Amount).IsAmountOrZero();
        RuleFor(x => x.Place).Must(SavingsPlaces.IsKnown).WithMessage(_ => Messages.PlaceRule);
        RuleFor(x => x).Must(IsWeightRight).WithMessage(_ => Messages.GoldWeightRule).OverridePropertyName(nameof(SavingsBody.Grams));
        RuleFor(x => x.IsForWearing).Must((body, worn) => worn != true || body is { Kind: SavingsKind.Gold, Place: SavingsPlaces.Jewellery }).WithMessage(_ => Messages.GoldWeightRule);
    }

    private static bool IsWeightRight(SavingsBody body) =>
        body.Grams is null && body.Karat is null
        || body is { Kind: SavingsKind.Gold, Grams: > 0 and <= MostGrams, Karat: { } karat } && body.Place != SavingsPlaces.GoldFund
            && GoldPrices.Karats.Contains((byte)Math.Clamp(karat, 0, byte.MaxValue)) && decimal.Round(body.Grams.Value, 3) == body.Grams;
}
