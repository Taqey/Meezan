using FluentValidation;
using Meezan.Application.Common.Admin;

namespace Meezan.Application.Features.Indices.Commands.SetIndexMember;

public sealed class SetIndexMemberCommandValidator : AbstractValidator<SetIndexMemberCommand>
{
    public SetIndexMemberCommandValidator() => RuleFor(x => x.WeightPct).IsPercentOrNull();
}
