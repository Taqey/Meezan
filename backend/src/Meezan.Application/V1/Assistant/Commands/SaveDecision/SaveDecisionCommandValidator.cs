using FluentValidation;
using Meezan.Application.V1.Common.Text;

namespace Meezan.Application.V1.Assistant.Commands.SaveDecision;

public sealed class SaveDecisionCommandValidator : AbstractValidator<SaveDecisionCommand>
{
    private const int MaxInputs = 20;

    public SaveDecisionCommandValidator()
    {
        RuleFor(x => x.Body.Tool).NotEmpty().Matches("^[A-Za-z0-9-]{1,40}$").WithMessage(_ => Messages.DecisionRule);
        RuleFor(x => x.Body.Inputs).Must(i => i is { Count: > 0 and <= MaxInputs } && i.Keys.All(k => k.Length is > 0 and <= 30)).WithMessage(_ => Messages.DecisionRule);
    }
}
