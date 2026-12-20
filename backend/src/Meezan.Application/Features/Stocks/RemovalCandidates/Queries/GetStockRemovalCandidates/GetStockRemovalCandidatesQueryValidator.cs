using FluentValidation;

namespace Meezan.Application.Features.Stocks.RemovalCandidates.Queries.GetStockRemovalCandidates;

public sealed class GetStockRemovalCandidatesQueryValidator : AbstractValidator<GetStockRemovalCandidatesQuery>
{
    public GetStockRemovalCandidatesQueryValidator()
    {
    }
}
