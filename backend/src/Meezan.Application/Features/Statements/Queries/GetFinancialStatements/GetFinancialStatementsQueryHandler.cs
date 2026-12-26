using MediatR;
using Meezan.Application.Common.Interfaces.Files;
using Meezan.Application.Common.Models;
using Meezan.Application.Common.Text;
using Meezan.Application.Features.Statements.Common.Dtos;

namespace Meezan.Application.Features.Statements.Queries.GetFinancialStatements;

public sealed class GetFinancialStatementsQueryHandler(IFinancialStatementStore store)
    : IRequestHandler<GetFinancialStatementsQuery, ApiResponse<IReadOnlyList<FinancialStatementDto>>>
{
    public async Task<ApiResponse<IReadOnlyList<FinancialStatementDto>>> Handle(GetFinancialStatementsQuery request, CancellationToken cancellationToken) =>
        ApiResponse<IReadOnlyList<FinancialStatementDto>>.Success(
            await store.ListAsync(request.Ticker, request.Year, request.Quarter, request.StatementType, cancellationToken),
            Messages.Done);
}
