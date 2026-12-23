using FluentValidation;
using Meezan.Application.V1.Admin.Common.Text;

namespace Meezan.Application.V1.Admin.Common;

/// <summary>Checks shared by the admin bodies.</summary>
public static class AdminRules
{
    public const int MaxTickers = 50;

    public static IRuleBuilderOptions<T, string> IsTicker<T>(this IRuleBuilder<T, string> rule) => rule
        .Matches("^[A-Z0-9][A-Z0-9._-]{0,15}$").WithMessage(_ => AdminMessages.TickerRule);

    public static IRuleBuilderOptions<T, string> IsName<T>(this IRuleBuilder<T, string> rule, int longest) => rule
        .NotEmpty().WithMessage(_ => AdminMessages.NameRule)
        .MaximumLength(longest).WithMessage(_ => AdminMessages.NameRule);

    public static IRuleBuilderOptions<T, string?> IsOptionalText<T>(this IRuleBuilder<T, string?> rule, int longest) => rule
        .MaximumLength(longest).WithMessage(_ => AdminMessages.NameRule);

    /// <summary>A price, or nothing.</summary>
    public static IRuleBuilderOptions<T, decimal?> IsPositiveOrNull<T>(this IRuleBuilder<T, decimal?> rule) => rule
        .Must(x => x is null or > 0 and < 100_000_000).WithMessage(_ => AdminMessages.NumberRule);

    public static IRuleBuilderOptions<T, decimal?> IsPercentOrNull<T>(this IRuleBuilder<T, decimal?> rule) => rule
        .Must(x => x is null or >= 0 and <= 100).WithMessage(_ => AdminMessages.PercentRule);
}
