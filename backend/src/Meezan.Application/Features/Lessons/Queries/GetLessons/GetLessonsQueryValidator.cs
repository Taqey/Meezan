using FluentValidation;
using Meezan.Application.Common.Validation;

namespace Meezan.Application.Features.Lessons.Queries.GetLessons;

public sealed class GetLessonsQueryValidator : AbstractValidator<GetLessonsQuery>
{
    public GetLessonsQueryValidator()
    {
        RuleFor(x => x.Page).IsPage();
        RuleFor(x => x.PageSize).IsPageSize();
    }
}
