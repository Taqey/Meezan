using MediatR;
using Meezan.Application.Common.Interfaces.Persistence.V1;
using Meezan.Application.Common.Interfaces.Security;
using Meezan.Application.Common.Models.Response;
using Meezan.Application.V1.Admin.Common;
using Meezan.Application.V1.Common;
using Meezan.Application.V1.Common.Text;

namespace Meezan.Application.V1.Admin.Funds.Commands.UpdateManager;

public sealed class UpdateManagerCommandHandler(IUnitOfWork work, ICurrentUser currentUser, TimeProvider time) : IRequestHandler<UpdateManagerCommand, ApiResponse>
{
    public async Task<ApiResponse> Handle(UpdateManagerCommand request, CancellationToken cancellationToken)
    {
        if (await work.Funds.GetManagerAsync(request.Code, cancellationToken) is not { } manager) return ApiResponse.NotFound(Messages.NotFound);

        var (body, before) = (request.Body, new { manager.NameAr, manager.NameEn, manager.Logo });
        (manager.NameAr, manager.NameEn, manager.Logo) = (body.NameAr.Trim(), body.NameEn.Trim(), body.Logo);
        var codes = (await work.Funds.GetByManagerAsync(manager.Id, cancellationToken)).Select(f => f.Code);
        work.RecordChange(currentUser, time.UtcNow(), AuditEntities.AssetManager, manager.Code, before, body, FundTags.For(codes));
        await work.SaveChangesAsync(cancellationToken);
        return ApiResponse.Success(Messages.Saved);
    }
}
