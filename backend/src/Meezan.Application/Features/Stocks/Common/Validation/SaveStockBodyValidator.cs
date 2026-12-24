using FluentValidation;
using Meezan.Application.Common.Admin;
using Meezan.Application.Common.Admin.Text;
using Meezan.Application.Features.Stocks.Common.Dtos;

namespace Meezan.Application.Features.Stocks.Common.Validation;

public sealed class SaveStockBodyValidator : AbstractValidator<SaveStockBody>
{
    private static readonly string[] Currencies = ["EGP", "USD", "EUR"];

    public SaveStockBodyValidator()
    {
        RuleFor(x => x.OfficialNameAr).IsName(200);
        RuleFor(x => x.OfficialNameEn).IsOptionalText(200);
        RuleFor(x => x.DisplayName).IsOptionalText(100);
        RuleFor(x => x.DisplayNameEn).IsOptionalText(100);
        RuleFor(x => x.Logo).IsOptionalText(300);
        RuleFor(x => x.Currency).Must(Currencies.Contains).WithMessage(_ => AdminMessages.CurrencyRule);
    }
}
