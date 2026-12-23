using FluentValidation;
using Meezan.Application.V1.Portfolio.Validation;

namespace Meezan.Application.V1.Portfolio.Commands.UpdatePicks;

public sealed class UpdatePicksCommandValidator : AbstractValidator<UpdatePicksCommand>
{
    public UpdatePicksCommandValidator() => RuleFor(x => x.Tickers).IsPicks();
}
