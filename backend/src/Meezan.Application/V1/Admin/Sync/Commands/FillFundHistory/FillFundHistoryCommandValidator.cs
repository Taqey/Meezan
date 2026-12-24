using FluentValidation;
using Meezan.Application.V1.Admin.Sync.Commands.RefreshFundDetails;
using Meezan.Application.V1.Common.Text;

namespace Meezan.Application.V1.Admin.Sync.Commands.FillFundHistory;

public sealed class FillFundHistoryCommandValidator : AbstractValidator<FillFundHistoryCommand>
{
    public FillFundHistoryCommandValidator()
    {
        RuleFor(x => x.Codes).Must(codes => codes is null or { Count: > 0 and <= RefreshFundDetailsCommandValidator.Most }).WithMessage(_ => Messages.FewFundsRule);
        RuleFor(x => x.Overwrite).Equal(false).When(x => x.Codes is null).WithMessage(_ => Messages.FewFundsRule);
    }
}
