using FluentValidation;
using Meezan.Application.Common.Text;

namespace Meezan.Application.Features.Portfolio.Common.Validation;

public static class TickerListRules
{
    private const int MaxPicks = 20;

    public static IRuleBuilderOptions<T, IReadOnlyList<string>> IsPicks<T>(this IRuleBuilder<T, IReadOnlyList<string>> rule) => rule
        .Must(list => list is { Count: <= MaxPicks } && list.All(t => t is { Length: > 0 and <= 16 })).WithMessage(_ => Messages.PicksRule);
}
