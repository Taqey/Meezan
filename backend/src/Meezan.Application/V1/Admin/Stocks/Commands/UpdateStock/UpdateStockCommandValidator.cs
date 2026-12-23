using FluentValidation;
using Meezan.Application.V1.Admin.Stocks.Validation;

namespace Meezan.Application.V1.Admin.Stocks.Commands.UpdateStock;

public sealed class UpdateStockCommandValidator : AbstractValidator<UpdateStockCommand>
{
    public UpdateStockCommandValidator() => RuleFor(x => x.Body).SetValidator(new SaveStockBodyValidator());
}
