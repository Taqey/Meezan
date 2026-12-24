using FluentValidation;
using Meezan.Application.V1.Admin.Common.Text;
using Meezan.Domain.Market;

namespace Meezan.Application.V1.Admin.Shariah.Commands.SaveReport;

public sealed class SaveReportCommandValidator : AbstractValidator<SaveReportCommand>
{
    public SaveReportCommandValidator() => RuleFor(x => x.Source).Must(ShariahSources.WithReports.Contains).WithMessage(_ => AdminMessages.SourceRule);
}
