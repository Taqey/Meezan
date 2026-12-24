using FluentValidation;
using Meezan.Application.Common.Text;
using Meezan.Application.Common.Validation;

namespace Meezan.Application.Features.Watchlist.Commands.AddFavourite;

public sealed class AddFavouriteCommandValidator : AbstractValidator<AddFavouriteCommand>
{
    public AddFavouriteCommandValidator()
    {
        RuleFor(x => x.Body.Kind).IsInEnum().WithMessage(_ => Messages.InvalidRequest);
        RuleFor(x => x.Body.Code).IsPresent();
    }
}
