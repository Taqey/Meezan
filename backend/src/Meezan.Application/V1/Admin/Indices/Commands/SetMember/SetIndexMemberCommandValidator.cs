using FluentValidation;
using Meezan.Application.V1.Admin.Common;

namespace Meezan.Application.V1.Admin.Indices.Commands.SetMember;

public sealed class SetIndexMemberCommandValidator : AbstractValidator<SetIndexMemberCommand>
{
    public SetIndexMemberCommandValidator() => RuleFor(x => x.WeightPct).IsPercentOrNull();
}
