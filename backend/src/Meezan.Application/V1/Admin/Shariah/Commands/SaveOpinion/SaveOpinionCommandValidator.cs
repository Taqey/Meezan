using FluentValidation;
using Meezan.Application.V1.Admin.Common;
using Meezan.Application.V1.Admin.Common.Text;
using Meezan.Domain.Market;

namespace Meezan.Application.V1.Admin.Shariah.Commands.SaveOpinion;

public sealed class SaveOpinionCommandValidator : AbstractValidator<SaveOpinionCommand>
{
    public SaveOpinionCommandValidator()
    {
        RuleFor(x => x.Source).Must(ShariahSources.All.Contains).WithMessage(_ => AdminMessages.SourceRule);
        RuleFor(x => x.Body.Percentage).IsPercentOrNull();
        RuleFor(x => x.Body.Note).IsOptionalText(1000);
    }
}
