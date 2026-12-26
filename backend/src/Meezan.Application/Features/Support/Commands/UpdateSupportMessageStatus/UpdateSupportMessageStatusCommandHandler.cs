using MediatR;
using Meezan.Application.Common;
using Meezan.Application.Common.Admin;
using Meezan.Application.Common.Interfaces.Repositories;
using Meezan.Application.Common.Interfaces.Security;
using Meezan.Application.Common.Models;
using Meezan.Application.Common.Text;

namespace Meezan.Application.Features.Support.Commands.UpdateSupportMessageStatus;

public sealed class UpdateSupportMessageStatusCommandHandler(IUnitOfWork work, ICurrentUser currentUser, TimeProvider time)
    : IRequestHandler<UpdateSupportMessageStatusCommand, ApiResponse>
{
    public async Task<ApiResponse> Handle(UpdateSupportMessageStatusCommand request, CancellationToken cancellationToken)
    {
        var message = await work.System.GetSupportMessageAsync(request.Id, cancellationToken);
        if (message is null)
            return ApiResponse.NotFound(Messages.NotFound);

        var beforeStatus = message.HandledAt is null ? "open" : "resolved";
        var isOpen = request.Status.Equals("open", StringComparison.OrdinalIgnoreCase);
        var now = time.UtcNow();
        message.HandledAt = isOpen ? null : now;
        var afterStatus = isOpen ? "open" : "resolved";

        work.RecordChange(
            currentUser,
            now,
            AuditEntities.SupportMessage,
            message.Id.ToString(),
            new { status = beforeStatus },
            new { status = afterStatus });
        await work.SaveChangesAsync(cancellationToken);
        return ApiResponse.Success(Messages.Saved);
    }
}
