using FluentValidation;
using Meezan.Application.Common.Validation;

namespace Meezan.Application.Features.Lessons.Queries.GetAdminLessons;

public sealed class GetAdminLessonsQueryValidator : AbstractValidator<GetAdminLessonsQuery>
{
    public GetAdminLessonsQueryValidator()
    {
        RuleFor(x => x.Page).IsPage();
        RuleFor(x => x.PageSize).IsPageSize();
    }
}
