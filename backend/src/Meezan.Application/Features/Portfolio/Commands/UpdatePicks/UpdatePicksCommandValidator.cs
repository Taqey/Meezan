using FluentValidation;
using Meezan.Application.Features.Portfolio.Common.Validation;

namespace Meezan.Application.Features.Portfolio.Commands.UpdatePicks;

public sealed class UpdatePicksCommandValidator : AbstractValidator<UpdatePicksCommand>
{
    public UpdatePicksCommandValidator() => RuleFor(x => x.Tickers).IsPicks();
}
