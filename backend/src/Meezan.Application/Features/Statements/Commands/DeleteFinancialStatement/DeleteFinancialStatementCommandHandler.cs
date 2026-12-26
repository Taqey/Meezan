using MediatR;
using Meezan.Application.Common;
using Meezan.Application.Common.Admin;
using Meezan.Application.Common.Interfaces.Files;
using Meezan.Application.Common.Interfaces.Repositories;
using Meezan.Application.Common.Interfaces.Security;
using Meezan.Application.Common.Models;
using Meezan.Application.Common.Text;

namespace Meezan.Application.Features.Statements.Commands.DeleteFinancialStatement;

public sealed class DeleteFinancialStatementCommandHandler(
    IFinancialStatementStore store,
    IUnitOfWork work,
    ICurrentUser user,
    TimeProvider time) : IRequestHandler<DeleteFinancialStatementCommand, ApiResponse>
{
    public async Task<ApiResponse> Handle(DeleteFinancialStatementCommand request, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.Id)) return ApiResponse.NotFound("Financial statement not found.");
        if (!await store.DeleteAsync(request.Id.Trim(), cancellationToken)) return ApiResponse.NotFound("Financial statement not found.");

        work.RecordChange(user, time.UtcNow(), AuditEntities.FinancialStatement, request.Id.Trim(), new { id = request.Id.Trim() }, null);
        await work.SaveChangesAsync(cancellationToken);
        return ApiResponse.Success(Messages.Done);
    }
}
