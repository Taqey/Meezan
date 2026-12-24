using FluentValidation;
using Meezan.Application.V1.Admin.Common.Text;
using Meezan.Application.V1.Common.Validation;
using Meezan.Domain.Market;

namespace Meezan.Application.V1.Admin.Shariah.Commands.ImportOpinions;

public sealed class ImportOpinionsCommandValidator : AbstractValidator<ImportOpinionsCommand>
{
    private const int MaxTickers = 500;

    public ImportOpinionsCommandValidator(TimeProvider time)
    {
        RuleFor(x => x.Source).Must(ShariahSources.WithReports.Contains).WithMessage(_ => AdminMessages.SourceRule);
        RuleFor(x => x.Body.ReportedOn).IsPastDay(time);
        RuleFor(x => x.Body).Cascade(CascadeMode.Stop)
            .Must(x => x is { Compliant: not null, NonCompliant: not null } && x.Compliant.Count + x.NonCompliant.Count is > 0 and <= MaxTickers).WithMessage(_ => AdminMessages.GrowthRows)
            .Must(x => !x.Compliant.Intersect(x.NonCompliant, StringComparer.OrdinalIgnoreCase).Any()).WithMessage(_ => AdminMessages.BothLists);
    }
}
