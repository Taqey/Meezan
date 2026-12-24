using FluentValidation;
using Meezan.Application.V1.Common.Validation;

namespace Meezan.Application.V1.Academy.Queries.GetLessons;

public sealed class GetLessonsQueryValidator : AbstractValidator<GetLessonsQuery>
{
    public GetLessonsQueryValidator()
    {
        RuleFor(x => x.Page).IsPage();
        RuleFor(x => x.PageSize).IsPageSize();
    }
}
