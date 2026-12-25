using FluentValidation;
using Meezan.Application.Common;
using Meezan.Application.Common.Text;
using Meezan.Domain.Services.Gold;

namespace Meezan.Application.Features.Settings.Commands.UpdateGold;

public sealed class UpdateGoldCommandValidator : AbstractValidator<UpdateGoldCommand>
{
    public UpdateGoldCommandValidator(TimeProvider time)
    {
        RuleFor(x => x.Karat).Must(karat => karat == GoldPrices.Base).WithMessage(_ => Messages.InvalidRequest);
        RuleFor(x => x.Body.PricePerGram).InclusiveBetween(100, 1_000_000).WithMessage(_ => Messages.InvalidRequest);
        RuleFor(x => x.Body.BuyPerGram).Must((command, buy) => buy is null || (buy >= 100 && buy <= command.Body.PricePerGram)).WithMessage(_ => Messages.InvalidRequest);
        RuleFor(x => x.Body.Source).NotEmpty().WithMessage(_ => Messages.SourceRule).MaximumLength(100).WithMessage(_ => Messages.SourceRule);
        RuleFor(x => x.Body.PricedOn).Must(day => day.Year >= 2000 && day <= time.CairoToday()).WithMessage(_ => Messages.SourceRule);
    }
}
