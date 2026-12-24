using FluentValidation;
using Meezan.Application.Common.Text;
using Meezan.Application.Features.DataSources.Commands.RefreshFundDetails;

namespace Meezan.Application.Features.DataSources.Commands.FillFundHistory;

public sealed class FillFundHistoryCommandValidator : AbstractValidator<FillFundHistoryCommand>
{
    public FillFundHistoryCommandValidator()
    {
        RuleFor(x => x.Codes).Must(codes => codes is null or { Count: > 0 and <= RefreshFundDetailsCommandValidator.Most }).WithMessage(_ => Messages.FewFundsRule);
        RuleFor(x => x.Overwrite).Equal(false).When(x => x.Codes is null).WithMessage(_ => Messages.FewFundsRule);
    }
}
