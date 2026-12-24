using FluentValidation;
using Meezan.Application.V1.Common.Validation;

namespace Meezan.Application.V1.Admin.Academy.Queries.GetAdminLessons;

public sealed class GetAdminLessonsQueryValidator : AbstractValidator<GetAdminLessonsQuery>
{
    public GetAdminLessonsQueryValidator()
    {
        RuleFor(x => x.Page).IsPage();
        RuleFor(x => x.PageSize).IsPageSize();
    }
}
