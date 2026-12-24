using FluentValidation;
using Meezan.Application.Common.Text;
using Meezan.Application.Common.Validation;
using Meezan.Application.Features.Commitments.Common.Dtos;
using Meezan.Domain.Common;
using Meezan.Domain.Enums.Money;
using Meezan.Domain.Services.Commitments;

namespace Meezan.Application.Features.Commitments.Common.Validation;

public sealed class CommitmentBodyValidator : AbstractValidator<CommitmentBody>
{
    private const int MaxMonths = 60;
    private const int MaxPayments = 600;
    private static readonly DateOnly Oldest = new(2000, 1, 1);
    private static readonly DateOnly Latest = new(2100, 1, 1);

    public CommitmentBodyValidator()
    {
        RuleFor(x => x.Type).IsInEnum().WithMessage(_ => Messages.CommitmentTermsRule);
        RuleFor(x => x.Name).MaximumLength(100).WithMessage(_ => Messages.NameTooLong);
        RuleFor(x => x.Amount).IsAmount();
        RuleFor(x => x.EveryMonths).InclusiveBetween(0, MaxMonths).WithMessage(_ => Messages.CommitmentTermsRule);
        RuleFor(x => x.NextDue).Must(IsUsable).WithMessage(_ => Messages.CommitmentTermsRule);
        RuleFor(x => x.PaymentsLeft).InclusiveBetween(0, MaxPayments).WithMessage(_ => Messages.CommitmentTermsRule);
        RuleFor(x => x.PaymentsTotal).InclusiveBetween(1, MaxPayments).WithMessage(_ => Messages.CommitmentTermsRule);
        RuleFor(x => x).Must(x => x.PaymentsLeft is null || x.PaymentsTotal is null || x.PaymentsLeft <= x.PaymentsTotal).WithMessage(_ => Messages.CommitmentTermsRule);
        RuleFor(x => x.YearlyRate).InclusiveBetween(0, 1000).WithMessage(_ => Messages.CommitmentTermsRule);
        RuleFor(x => x.CashPrice!.Value).IsAmount().When(x => x.CashPrice is not null);
        RuleFor(x => x.AlreadyReserved).IsAmountOrZero();
        RuleFor(x => x).Must(HasGameyaWhenNeeded).WithMessage(_ => Messages.GameyaRule);
    }

    private static bool IsUsable(DateOnly day) => day >= Oldest && day < Latest;

    /// <summary>The payout comes in one of the months of the gam'eya.</summary>
    private static bool HasGameyaWhenNeeded(CommitmentBody body)
    {
        if (body.Type != CommitmentType.Gameya) return body.Gameya is null;
        if (body.Gameya is not { } g || g.Payout < body.Amount || g.Payout > ValidationRules.MaxAmount || body.Amount <= 0) return false;
        if (!IsUsable(g.StartMonth) || !IsUsable(g.PayoutMonth) || g.Payout / body.Amount > MaxPayments) return false;
        var status = GameyaStatus.Calculate(new(g.StartMonth, body.Amount, false, new(g.StartMonth, g.Payout, g.PayoutMonth)));
        return Calendar.MonthsBetween(g.StartMonth, g.PayoutMonth) >= 0 && Calendar.MonthsBetween(g.PayoutMonth, status.EndMonth) >= 0;
    }
}
