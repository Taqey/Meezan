using MediatR;
using Meezan.Application.Common.Interfaces.Persistence.V1;
using Meezan.Application.Common.Interfaces.Security;
using Meezan.Application.Common.Models.Response;
using Meezan.Application.V1.Admin.Common;
using Meezan.Application.V1.Admin.Common.Text;
using Meezan.Application.V1.Admin.Shariah.Interfaces;
using Meezan.Application.V1.Common;
using Meezan.Application.V1.Common.Text;

namespace Meezan.Application.V1.Admin.Shariah.Commands.SaveReport;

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
