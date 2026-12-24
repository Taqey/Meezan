using FluentValidation;
using Meezan.Application.Common.Text;
using Meezan.Application.Features.DataSources.Common.Helpers;

namespace Meezan.Application.Features.DataSources.Commands.FillFundHistory;

public sealed class FillFundHistoryCommandValidator : AbstractValidator<FillFundHistoryCommand>
{
    public FillFundHistoryCommandValidator() =>
        RuleFor(x => x.Codes).Must(codes => codes is { Count: > 0 and <= FundsAtOnce.Most }).WithMessage(_ => Messages.FewFundsRule);
}
