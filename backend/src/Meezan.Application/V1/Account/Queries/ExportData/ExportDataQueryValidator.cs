using FluentValidation;
using Meezan.Application.V1.Common.Text;

namespace Meezan.Application.V1.Account.Queries.ExportData;

public sealed class ExportDataQueryValidator : AbstractValidator<ExportDataQuery>
{
    public ExportDataQueryValidator() => RuleFor(x => x.Parts).Must(p => p is { Count: > 0 } && p.All(Enum.IsDefined)).WithMessage(_ => Messages.ExportRule);
}
