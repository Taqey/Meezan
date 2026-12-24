using FluentValidation;
using Meezan.Application.Common.Admin;
using Meezan.Application.Common.Admin.Text;
using Meezan.Domain.Constants;

namespace Meezan.Application.Features.Shariah.Commands.SaveOpinion;

public sealed class SaveOpinionCommandValidator : AbstractValidator<SaveOpinionCommand>
{
    public SaveOpinionCommandValidator()
    {
        RuleFor(x => x.Source).Must(ShariahSources.All.Contains).WithMessage(_ => AdminMessages.SourceRule);
        RuleFor(x => x.Body.Percentage).IsPercentOrNull();
        RuleFor(x => x.Body.Note).IsOptionalText(1000);
    }
}
