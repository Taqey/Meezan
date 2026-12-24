using MediatR;
using Meezan.Application.Common;
using Meezan.Application.Common.Admin;
using Meezan.Application.Common.Admin.Text;
using Meezan.Application.Common.Interfaces.Files;
using Meezan.Application.Common.Interfaces.Repositories;
using Meezan.Application.Common.Interfaces.Security;
using Meezan.Application.Common.Models;
using Meezan.Application.Common.Text;

namespace Meezan.Application.Features.Shariah.Commands.SaveReport;

public sealed class SaveReportCommandHandler(IReportFiles files, IUnitOfWork work, ICurrentUser user, TimeProvider time) : IRequestHandler<SaveReportCommand, ApiResponse>
{
    public async Task<ApiResponse> Handle(SaveReportCommand request, CancellationToken cancellationToken)
    {
        if (!await files.SaveAsync(request.Source, request.File, cancellationToken)) return ApiResponse.Failure(AdminMessages.PdfRule);
        work.RecordChange(user, time.UtcNow(), AuditEntities.ShariahOpinion, $"{request.Source}:report", null, new { uploaded = true });
        await work.SaveChangesAsync(cancellationToken);
        return ApiResponse.Success(Messages.Saved);
    }
}
