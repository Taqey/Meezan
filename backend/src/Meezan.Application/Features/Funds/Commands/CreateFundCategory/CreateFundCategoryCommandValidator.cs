using FluentValidation;
using Meezan.Application.Common.Admin;
using Meezan.Application.Features.Funds.Common.Validation;

namespace Meezan.Application.Features.Funds.Commands.CreateFundCategory;

public sealed class CreateFundCategoryCommandValidator : AbstractValidator<CreateFundCategoryCommand>
{
    public CreateFundCategoryCommandValidator()
    {
        RuleFor(x => x.Body.Slug).IsSlug();
        RuleFor(x => x.Body.NameAr).IsCategoryName();
        RuleFor(x => x.Body.NameEn).IsCategoryName();
        RuleFor(x => x.Body.SortOrder).IsSortOrder();
        RuleFor(x => x.Body.NoteAr).IsOptionalText(200);
        RuleFor(x => x.Body.NoteEn).IsOptionalText(200);
    }
}
