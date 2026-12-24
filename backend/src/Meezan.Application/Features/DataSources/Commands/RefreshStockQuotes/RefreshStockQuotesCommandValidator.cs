using FluentValidation;
using Meezan.Application.Common.Admin;
using Meezan.Application.Common.Admin.Text;

namespace Meezan.Application.Features.DataSources.Commands.RefreshStockQuotes;

public sealed class RefreshStockQuotesCommandValidator : AbstractValidator<RefreshStockQuotesCommand>
{
    public RefreshStockQuotesCommandValidator() =>
        RuleFor(x => x.Tickers).Must(x => x is null or { Count: > 0 and <= AdminRules.MaxTickers }).WithMessage(_ => AdminMessages.TickersRule);
}
