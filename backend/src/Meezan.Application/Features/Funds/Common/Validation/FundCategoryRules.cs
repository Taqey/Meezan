using FluentValidation;
using Meezan.Application.Common.Text;

namespace Meezan.Application.Features.Funds.Common.Validation;

public static class FundCategoryRules
{
    private const int MaxCodes = 200;

    public static IRuleBuilderOptions<T, string> IsCategoryName<T>(this IRuleBuilder<T, string> rule) => rule
        .NotEmpty().WithMessage(_ => Messages.CategoryNamesRule)
        .MaximumLength(100).WithMessage(_ => Messages.CategoryNamesRule);

    /// <summary>Lowercase words joined by dashes, as in a web address.</summary>
    public static IRuleBuilderOptions<T, string> IsSlug<T>(this IRuleBuilder<T, string> rule) => rule
        .NotEmpty().WithMessage(_ => Messages.CategorySlugRule)
        .Matches("^[a-z0-9]+(-[a-z0-9]+)*$").WithMessage(_ => Messages.CategorySlugRule)
        .MaximumLength(60).WithMessage(_ => Messages.CategorySlugRule);

    public static IRuleBuilderOptions<T, int> IsSortOrder<T>(this IRuleBuilder<T, int> rule) => rule.InclusiveBetween(0, 1000).WithMessage(_ => Messages.InvalidRequest);

    public static IRuleBuilderOptions<T, IReadOnlyList<string>> IsFundCodes<T>(this IRuleBuilder<T, IReadOnlyList<string>> rule) => rule
        .Must(codes => codes is { Count: > 0 and <= MaxCodes } && codes.All(c => c is { Length: > 0 and <= 16 })).WithMessage(_ => Messages.FundCodesRule);
}
