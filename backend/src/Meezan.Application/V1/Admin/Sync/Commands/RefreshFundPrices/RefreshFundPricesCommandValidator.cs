using FluentValidation;
using Meezan.Application.V1.Admin.Sync.Commands.RefreshFundDetails;
using Meezan.Application.V1.Common.Text;

namespace Meezan.Application.V1.Admin.Sync.Commands.RefreshFundPrices;

public sealed class RefreshFundPricesCommandValidator : AbstractValidator<RefreshFundPricesCommand>
{
    public RefreshFundPricesCommandValidator() =>
        RuleFor(x => x.Codes).Must(codes => codes is null or { Count: > 0 and <= RefreshFundDetailsCommandValidator.Most }).WithMessage(_ => Messages.FewFundsRule);
}
