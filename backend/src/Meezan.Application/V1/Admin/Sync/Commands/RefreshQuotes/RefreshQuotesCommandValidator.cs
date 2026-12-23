using FluentValidation;
using Meezan.Application.V1.Admin.Common;
using Meezan.Application.V1.Admin.Common.Text;

namespace Meezan.Application.V1.Admin.Sync.Commands.RefreshQuotes;

public sealed class RefreshQuotesCommandValidator : AbstractValidator<RefreshQuotesCommand>
{
    public RefreshQuotesCommandValidator() =>
        RuleFor(x => x.Tickers).Must(x => x is null or { Count: > 0 and <= AdminRules.MaxTickers }).WithMessage(_ => AdminMessages.TickersRule);
}
