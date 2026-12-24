using FluentValidation;
using Meezan.Application.Common.Text;
using Meezan.Application.Common.Validation;
using Meezan.Application.Features.Watchlist.Common.Dtos;
using Meezan.Domain.Enums.Users;

namespace Meezan.Application.Features.Watchlist.Commands.AddAlert;

public sealed class AddAlertCommandValidator : AbstractValidator<AddAlertCommand>
{
    public AddAlertCommandValidator()
    {
        RuleFor(x => x.Body.Kind).IsInEnum().WithMessage(_ => Messages.InvalidRequest);
        RuleFor(x => x.Body.Code).IsPresent();
        RuleFor(x => x.Body.Rule).IsInEnum().WithMessage(_ => Messages.AlertRuleMessage);
        RuleFor(x => x.Body).Must(b => NeedsPrice(b.Rule) ? b.Threshold is > 0 and <= ValidationRules.MaxAmount : b.Threshold is null && b.Kind == FavouriteKind.Stock).WithMessage(_ => Messages.AlertRuleMessage);
    }

    private static bool NeedsPrice(AlertRule rule) => rule is AlertRule.PriceAbove or AlertRule.PriceBelow;
}
