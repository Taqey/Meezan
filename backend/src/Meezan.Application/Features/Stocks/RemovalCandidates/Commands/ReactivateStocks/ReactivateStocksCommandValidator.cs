using FluentValidation;

namespace Meezan.Application.Features.Stocks.RemovalCandidates.Commands.ReactivateStocks;

public sealed class ReactivateStocksCommandValidator : AbstractValidator<ReactivateStocksCommand>
{
    public ReactivateStocksCommandValidator()
    {
    }
}
