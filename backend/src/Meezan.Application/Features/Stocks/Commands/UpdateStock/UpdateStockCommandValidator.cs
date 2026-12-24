using FluentValidation;
using Meezan.Application.Features.Stocks.Common.Validation;

namespace Meezan.Application.Features.Stocks.Commands.UpdateStock;

public sealed class UpdateStockCommandValidator : AbstractValidator<UpdateStockCommand>
{
    public UpdateStockCommandValidator() => RuleFor(x => x.Body).SetValidator(new SaveStockBodyValidator());
}
