using MediatR;
using Meezan.Application.Common;
using Meezan.Application.Common.Admin;
using Meezan.Application.Common.Interfaces.Files;
using Meezan.Application.Common.Interfaces.Repositories;
using Meezan.Application.Common.Interfaces.Security;
using Meezan.Application.Common.Models;
using Meezan.Application.Common.Text;
using Meezan.Application.Features.Statements.Common.Dtos;
using Meezan.Application.Features.Statements.Common.Helpers;

namespace Meezan.Application.Features.Statements.Commands.UploadFinancialStatement;

public sealed class UploadFinancialStatementCommandHandler(
    IFinancialStatementStore store,
    IUnitOfWork work,
    ICurrentUser user,
    TimeProvider time) : IRequestHandler<UploadFinancialStatementCommand, ApiResponse<FinancialStatementDto>>
{
    public async Task<ApiResponse<FinancialStatementDto>> Handle(UploadFinancialStatementCommand request, CancellationToken cancellationToken)
    {
        if (FinancialStatementValidation.Validate(request.Ticker, request.Year, request.Quarter, request.StatementType, request.FileName, request.FileLength) is { } error)
            return ApiResponse<FinancialStatementDto>.Failure(error);

        var ticker = request.Ticker.Trim().ToUpperInvariant();
        var quarter = FinancialStatementValidation.NormalizeQuarter(request.Quarter);
        var statementType = FinancialStatementValidation.NormalizeStatementType(request.StatementType);
        var now = time.UtcNow();

        var saved = await store.SaveAsync(
            ticker,
            request.Year,
            quarter,
            statementType,
            request.FileName,
            string.IsNullOrWhiteSpace(request.ContentType) ? "application/octet-stream" : request.ContentType,
            request.Content,
            user.UserId,
            now,
            cancellationToken);

        work.RecordChange(user, now, AuditEntities.FinancialStatement, saved.Id, null, saved);
        await work.SaveChangesAsync(cancellationToken);
        return ApiResponse<FinancialStatementDto>.Success(saved, Messages.Saved);
    }
}
