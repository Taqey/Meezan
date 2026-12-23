using FluentValidation;
using Meezan.Application.V1.Admin.Common;
using Meezan.Application.V1.Admin.Common.Text;

namespace Meezan.Application.V1.Admin.Stocks.Commands.UpdateNumbers;

public sealed class UpdateNumbersCommandValidator : AbstractValidator<UpdateNumbersCommand>
{
    private const decimal LargestAccount = 1_000_000;
    private const decimal LargestGrowth = 10_000;

    public UpdateNumbersCommandValidator()
    {
        RuleFor(x => x.Body.Price).IsPositiveOrNull();
        RuleFor(x => x.Body.Open).IsPositiveOrNull();
        RuleFor(x => x.Body.High).IsPositiveOrNull();
        RuleFor(x => x.Body.Low).IsPositiveOrNull();
        RuleFor(x => x.Body.NominalValue).IsPositiveOrNull();
        RuleFor(x => x.Body.SharesOutstanding).Must(x => x is null or > 0).WithMessage(_ => AdminMessages.NumberRule);
        RuleFor(x => x.Body.Eps).Must(x => x is null || Math.Abs(x.Value) < LargestAccount).WithMessage(_ => AdminMessages.NumberRule);
        RuleFor(x => x.Body.Bvps).Must(x => x is null || Math.Abs(x.Value) < LargestAccount).WithMessage(_ => AdminMessages.NumberRule);
        RuleFor(x => x.Body.ChangePct).Must(x => x is null || Math.Abs(x.Value) <= 100).WithMessage(_ => AdminMessages.NumberRule);
        RuleFor(x => x.Body.EarningsGrowthPct).Must(x => x is null || Math.Abs(x.Value) <= LargestGrowth).WithMessage(_ => AdminMessages.NumberRule);
        RuleFor(x => x.Body.RevenueGrowthPct).Must(x => x is null || Math.Abs(x.Value) <= LargestGrowth).WithMessage(_ => AdminMessages.NumberRule);
        RuleFor(x => x.Body).Must(x => !(x.High < x.Low || x.Price > x.High || x.Price < x.Low)).WithMessage(_ => AdminMessages.HighLowRule);
    }
}
