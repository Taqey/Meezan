using FluentValidation;
using Meezan.Application.V1.Admin.Common;
using Meezan.Application.V1.Admin.Funds.Validation;
using Meezan.Application.V1.Common.Text;

namespace Meezan.Application.V1.Admin.Funds.Commands.CreateFundCategory;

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
