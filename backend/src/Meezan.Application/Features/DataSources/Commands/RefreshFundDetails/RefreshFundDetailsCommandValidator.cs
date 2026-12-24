using FluentValidation;
using Meezan.Application.Common.Text;

namespace Meezan.Application.Features.DataSources.Commands.RefreshFundDetails;

public sealed class RefreshFundDetailsCommandValidator : AbstractValidator<RefreshFundDetailsCommand>
{
    /// <summary>The caller waits, so a few at a time; the job does them all.</summary>
    public const int Most = 3;

    public RefreshFundDetailsCommandValidator() => RuleFor(x => x.Codes).Must(codes => codes is null or { Count: > 0 and <= Most }).WithMessage(_ => Messages.FewFundsRule);
}
