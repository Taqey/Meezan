using FluentValidation;
using Meezan.Application.Common;
using Meezan.Application.Common.Text;
using Meezan.Domain.Enums.Money;

namespace Meezan.Application.Features.Auth.Common.Validation;

public static class PersonalDetailsRules
{
    private const int MinAge = 16;
    private const int MaxAge = 110;

    public static IRuleBuilderOptions<T, string> IsName<T>(this IRuleBuilder<T, string> rule) => rule
        .NotEmpty().WithMessage(_ => Messages.NameRule)
        .MaximumLength(50).WithMessage(_ => Messages.NameRule);

    public static IRuleBuilderOptions<T, int> IsBirthYear<T>(this IRuleBuilder<T, int> rule, TimeProvider time) => rule
        .Must(year => time.CairoToday().Year - year is >= MinAge and <= MaxAge).WithMessage(_ => Messages.BirthYearRule);

    public static IRuleBuilderOptions<T, IReadOnlyList<IncomeKind>> IsIncomeKinds<T>(this IRuleBuilder<T, IReadOnlyList<IncomeKind>> rule) => rule
        .Must(kinds => kinds is { Count: > 0 } && kinds.All(Enum.IsDefined) && kinds.Distinct().Count() == kinds.Count).WithMessage(_ => Messages.IncomeKindsRule);

    public static IRuleBuilderOptions<T, int> IsDependants<T>(this IRuleBuilder<T, int> rule) => rule
        .InclusiveBetween(0, 30).WithMessage(_ => Messages.DependantsRule);
}
