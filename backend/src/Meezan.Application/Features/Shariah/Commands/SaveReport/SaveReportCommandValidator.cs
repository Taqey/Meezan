using FluentValidation;
using Meezan.Application.Common.Admin.Text;
using Meezan.Domain.Constants;

namespace Meezan.Application.Features.Shariah.Commands.SaveReport;

public sealed class SaveReportCommandValidator : AbstractValidator<SaveReportCommand>
{
    public SaveReportCommandValidator() => RuleFor(x => x.Source).Must(ShariahSources.WithReports.Contains).WithMessage(_ => AdminMessages.SourceRule);
}
