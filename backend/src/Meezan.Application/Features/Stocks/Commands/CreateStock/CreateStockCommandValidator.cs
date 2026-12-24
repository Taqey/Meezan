using FluentValidation;
using Meezan.Application.Common.Admin;
using Meezan.Application.Features.Stocks.Common.Validation;

namespace Meezan.Application.Features.Stocks.Commands.CreateStock;

public sealed class CreateStockCommandValidator : AbstractValidator<CreateStockCommand>
{
    public CreateStockCommandValidator()
    {
        RuleFor(x => x.Ticker).IsTicker();
        RuleFor(x => x.Body).SetValidator(new SaveStockBodyValidator());
    }
}
