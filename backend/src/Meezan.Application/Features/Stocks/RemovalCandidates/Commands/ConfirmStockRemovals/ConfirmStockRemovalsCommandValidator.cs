using FluentValidation;

namespace Meezan.Application.Features.Stocks.RemovalCandidates.Commands.ConfirmStockRemovals;

public sealed class ConfirmStockRemovalsCommandValidator : AbstractValidator<ConfirmStockRemovalsCommand>
{
    public ConfirmStockRemovalsCommandValidator()
    {
    }
}
