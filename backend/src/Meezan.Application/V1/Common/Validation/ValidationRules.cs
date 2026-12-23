using FluentValidation;
using Meezan.Application.V1.Common.Text;

namespace Meezan.Application.V1.Common.Validation;

/// <summary>The checks shared by all bodies, with their sentences.</summary>
public static class ValidationRules
{
    /// <summary>Fits decimal(18,2) with room for sums.</summary>
    public const decimal MaxAmount = 1_000_000_000;

    private static readonly DateOnly Oldest = new(2000, 1, 1);

    public static IRuleBuilderOptions<T, decimal> IsAmount<T>(this IRuleBuilder<T, decimal> rule) => rule
        .GreaterThan(0).WithMessage(_ => Messages.AmountRule)
        .LessThanOrEqualTo(MaxAmount).WithMessage(_ => Messages.AmountTooBig);

    public static IRuleBuilderOptions<T, decimal?> IsAmountOrZero<T>(this IRuleBuilder<T, decimal?> rule) => rule
        .GreaterThanOrEqualTo(0).WithMessage(_ => Messages.AmountNotNegative)
        .LessThanOrEqualTo(MaxAmount).WithMessage(_ => Messages.AmountTooBig);

    public static IRuleBuilderOptions<T, decimal> IsAmountOrZero<T>(this IRuleBuilder<T, decimal> rule) => rule
        .GreaterThanOrEqualTo(0).WithMessage(_ => Messages.AmountNotNegative)
        .LessThanOrEqualTo(MaxAmount).WithMessage(_ => Messages.AmountTooBig);

    public static IRuleBuilderOptions<T, DateOnly> IsPastDay<T>(this IRuleBuilder<T, DateOnly> rule, TimeProvider time) => rule
        .Must(day => day <= time.CairoToday()).WithMessage(_ => Messages.DateNotFuture)
        .GreaterThanOrEqualTo(Oldest).WithMessage(_ => Messages.DateTooOld);

    public static IRuleBuilderOptions<T, string> IsClientId<T>(this IRuleBuilder<T, string> rule) => rule
        .NotEmpty().WithMessage(_ => Messages.ClientIdRule)
        .MaximumLength(64).WithMessage(_ => Messages.ClientIdRule);

    public static IRuleBuilderOptions<T, string> IsEmail<T>(this IRuleBuilder<T, string> rule) => rule
        .NotEmpty().WithMessage(_ => Messages.EmailInvalid)
        .MaximumLength(256).WithMessage(_ => Messages.EmailInvalid)
        .Matches(@"^[^@\s]+@[^@\s]+\.[^@\s]+$").WithMessage(_ => Messages.EmailInvalid);

    public static IRuleBuilderOptions<T, string> IsNewPassword<T>(this IRuleBuilder<T, string> rule) => rule
        .Matches("^(?=.*[a-z])(?=.*[0-9]).{8,128}$").WithMessage(_ => Messages.PasswordRule);

    public static IRuleBuilderOptions<T, string> IsPresent<T>(this IRuleBuilder<T, string> rule) => rule
        .NotEmpty().WithMessage(_ => Messages.InvalidRequest)
        .MaximumLength(4096).WithMessage(_ => Messages.InvalidRequest);

    public static IRuleBuilderOptions<T, int> IsDayOfMonth<T>(this IRuleBuilder<T, int> rule) => rule
        .InclusiveBetween(1, 31).WithMessage(_ => Messages.DayRule);
}
