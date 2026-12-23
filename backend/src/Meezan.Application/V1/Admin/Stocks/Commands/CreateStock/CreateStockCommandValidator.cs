using FluentValidation;
using Meezan.Application.V1.Admin.Common;
using Meezan.Application.V1.Admin.Stocks.Validation;

namespace Meezan.Application.V1.Admin.Stocks.Commands.CreateStock;

public sealed class CreateStockCommandValidator : AbstractValidator<CreateStockCommand>
{
    public CreateStockCommandValidator()
    {
        RuleFor(x => x.Ticker).IsTicker();
        RuleFor(x => x.Body).SetValidator(new SaveStockBodyValidator());
    }
}
