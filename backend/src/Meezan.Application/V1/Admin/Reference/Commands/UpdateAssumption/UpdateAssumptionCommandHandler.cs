using MediatR;
using Meezan.Application.Common.Interfaces.Caching.V1;
using Meezan.Application.Common.Interfaces.Persistence.V1;
using Meezan.Application.Common.Interfaces.Security;
using Meezan.Application.Common.Models.Response;
using Meezan.Application.V1.Admin.Common;
using Meezan.Application.V1.Common;
using Meezan.Application.V1.Common.Text;

namespace Meezan.Application.V1.Admin.Reference.Commands.UpdateAssumption;

public sealed class UpdateAssumptionCommandHandler(IUnitOfWork work, ICurrentUser currentUser, TimeProvider time) : IRequestHandler<UpdateAssumptionCommand, ApiResponse>
{
    public async Task<ApiResponse> Handle(UpdateAssumptionCommand request, CancellationToken cancellationToken)
    {
        if (await work.Assistant.GetAssumptionAsync(request.Key, cancellationToken) is not { } assumption) return ApiResponse.NotFound(Messages.NotFound);

        var (body, now, before) = (request.Body, time.UtcNow(), new { assumption.Value, assumption.AsOf, assumption.Source });
        (assumption.Value, assumption.AsOf, assumption.Source, assumption.UpdatedAt, assumption.UpdatedBy) = (body.Value, body.AsOf, body.Source.Trim(), now, currentUser.RequiredId());
        work.RecordChange(currentUser, now, AuditEntities.Assumption, assumption.Key, before, body, CacheTags.Assumptions);
        await work.SaveChangesAsync(cancellationToken);
        return ApiResponse.Success(Messages.Saved);
    }
}
