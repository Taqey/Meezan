using MediatR;
using Meezan.Application.Common.Interfaces.Files;
using Meezan.Application.Common.Models;
using Meezan.Application.Common.Text;
using Meezan.Application.Features.Statements.Common.Dtos;

namespace Meezan.Application.Features.Statements.Queries.DownloadFinancialStatement;

public sealed class DownloadFinancialStatementQueryHandler(IFinancialStatementStore store)
    : IRequestHandler<DownloadFinancialStatementQuery, ApiResponse<FinancialStatementFileDto>>
{
    public async Task<ApiResponse<FinancialStatementFileDto>> Handle(
        DownloadFinancialStatementQuery request,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.Id))
            return ApiResponse<FinancialStatementFileDto>.NotFound(Messages.NotFound);

        return await store.OpenReadAsync(request.Id.Trim(), cancellationToken) is { } file
            ? ApiResponse<FinancialStatementFileDto>.Success(file, Messages.Done)
            : ApiResponse<FinancialStatementFileDto>.NotFound(Messages.NotFound);
    }
}
