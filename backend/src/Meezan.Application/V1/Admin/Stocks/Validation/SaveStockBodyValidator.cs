using FluentValidation;
using Meezan.Application.V1.Admin.Common;
using Meezan.Application.V1.Admin.Common.Text;
using Meezan.Application.V1.Contracts.Admin;

namespace Meezan.Application.V1.Admin.Stocks.Validation;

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
