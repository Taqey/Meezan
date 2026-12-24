using FluentValidation;
using Meezan.Application.Common.Admin;
using Meezan.Application.Common.Admin.Text;

namespace Meezan.Application.Features.DataSources.Commands.FillStockHistory;

public sealed class FillStockHistoryCommandValidator : AbstractValidator<FillStockHistoryCommand>
{
    public FillStockHistoryCommandValidator()
    {
        RuleFor(x => x.Tickers).Must(x => x is null or { Count: > 0 and <= AdminRules.MaxTickers }).WithMessage(_ => AdminMessages.TickersRule);
        RuleFor(x => x.Overwrite).Equal(false).When(x => x.Tickers is null).WithMessage(_ => AdminMessages.TickersRule);
    }
}
