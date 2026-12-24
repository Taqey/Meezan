using FluentValidation;
using Meezan.Application.V1.Admin.Common;
using Meezan.Application.V1.Admin.Funds.Validation;

namespace Meezan.Application.V1.Admin.Funds.Commands.UpdateFundCategory;

public sealed class UpdateFundCategoryCommandValidator : AbstractValidator<UpdateFundCategoryCommand>
{
    public UpdateFundCategoryCommandValidator()
    {
        RuleFor(x => x.Body.NameAr).IsCategoryName();
        RuleFor(x => x.Body.NameEn).IsCategoryName();
        RuleFor(x => x.Body.SortOrder).IsSortOrder();
        RuleFor(x => x.Body.NoteAr).IsOptionalText(200);
        RuleFor(x => x.Body.NoteEn).IsOptionalText(200);
    }
}
