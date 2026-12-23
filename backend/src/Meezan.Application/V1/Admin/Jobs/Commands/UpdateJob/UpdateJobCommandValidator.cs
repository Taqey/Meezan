using FluentValidation;
using Meezan.Application.V1.Admin.Common.Text;
using Meezan.Application.V1.Admin.Jobs.Helpers;

namespace Meezan.Application.V1.Admin.Jobs.Commands.UpdateJob;

public sealed class UpdateJobCommandValidator : AbstractValidator<UpdateJobCommand>
{
    public UpdateJobCommandValidator() =>
        RuleFor(x => x.Body.Schedule).Must(x => x is null || (x.Length <= 60 && CronSchedule.TryParse(x) is not null)).WithMessage(_ => AdminMessages.ScheduleRule);
}
