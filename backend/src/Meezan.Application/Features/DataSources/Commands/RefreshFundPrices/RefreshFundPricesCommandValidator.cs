using FluentValidation;
using Meezan.Application.Common.Text;
using Meezan.Application.Features.DataSources.Commands.RefreshFundDetails;

namespace Meezan.Application.Features.DataSources.Commands.RefreshFundPrices;

public sealed class RefreshFundPricesCommandValidator : AbstractValidator<RefreshFundPricesCommand>
{
    public RefreshFundPricesCommandValidator() =>
        RuleFor(x => x.Codes).Must(codes => codes is null or { Count: > 0 and <= RefreshFundDetailsCommandValidator.Most }).WithMessage(_ => Messages.FewFundsRule);
}
