using FluentValidation;
using Meezan.Application.V1.Admin.Funds.Validation;

namespace Meezan.Application.V1.Admin.Sync.Commands.RefreshFundPrices;

public sealed class RefreshFundPricesCommandValidator : AbstractValidator<RefreshFundPricesCommand>
{
    public RefreshFundPricesCommandValidator() => RuleFor(x => x.Codes!).IsFundCodes().When(x => x.Codes is not null);
}
