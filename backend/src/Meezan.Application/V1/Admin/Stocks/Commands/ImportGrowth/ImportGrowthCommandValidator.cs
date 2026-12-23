using FluentValidation;
using Meezan.Application.V1.Admin.Common;
using Meezan.Application.V1.Admin.Common.Text;
using Meezan.Application.V1.Common.Validation;

namespace Meezan.Application.V1.Admin.Stocks.Commands.ImportGrowth;

public sealed class ImportGrowthCommandValidator : AbstractValidator<ImportGrowthCommand>
{
    private const int MaxRows = 500;
    private const decimal LargestGrowth = 10_000;

    public ImportGrowthCommandValidator(TimeProvider time)
    {
        RuleFor(x => x.Body.AsOf).IsPastDay(time);
        RuleFor(x => x.Body.Source).IsName(60);
        RuleFor(x => x.Body.Rows).Must(x => x is { Count: > 0 and <= MaxRows } && x.DistinctBy(r => r.Ticker).Count() == x.Count).WithMessage(_ => AdminMessages.GrowthRows);
        RuleForEach(x => x.Body.Rows).Must(x => Fits(x.EarningsGrowthPct) && Fits(x.RevenueGrowthPct)).WithMessage(_ => AdminMessages.NumberRule);
    }

    private static bool Fits(decimal? growth) => growth is null || Math.Abs(growth.Value) <= LargestGrowth;
}
