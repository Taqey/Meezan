using FluentValidation;
using Meezan.Application.Common.Admin.Text;
using Meezan.Application.Features.DataSources.Common.Helpers;

namespace Meezan.Application.Features.DataSources.Commands.UpdateJob;

public sealed class UpdateJobCommandValidator : AbstractValidator<UpdateJobCommand>
{
    public UpdateJobCommandValidator() =>
        RuleFor(x => x.Body.Schedule).Must(x => x is null || (x.Length <= 60 && CronSchedule.TryParse(x) is not null)).WithMessage(_ => AdminMessages.ScheduleRule);
}
