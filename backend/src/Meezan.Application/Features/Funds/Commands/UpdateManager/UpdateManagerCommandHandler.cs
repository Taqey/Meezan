using MediatR;
using Meezan.Application.Common;
using Meezan.Application.Common.Admin;
using Meezan.Application.Common.Interfaces.Repositories;
using Meezan.Application.Common.Interfaces.Security;
using Meezan.Application.Common.Models;
using Meezan.Application.Common.Text;

namespace Meezan.Application.Features.Funds.Commands.UpdateManager;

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
