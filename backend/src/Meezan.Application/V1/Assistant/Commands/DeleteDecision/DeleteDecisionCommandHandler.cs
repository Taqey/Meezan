using MediatR;
using Meezan.Application.Common.Interfaces.Persistence.V1;
using Meezan.Application.Common.Interfaces.Security;
using Meezan.Application.Common.Models.Response;
using Meezan.Application.V1.Common;
using Meezan.Application.V1.Common.Text;

namespace Meezan.Application.V1.Assistant.Commands.DeleteDecision;

public sealed class DeleteDecisionCommandHandler(IUnitOfWork work, ICurrentUser currentUser) : IRequestHandler<DeleteDecisionCommand, ApiResponse>
{
    public async Task<ApiResponse> Handle(DeleteDecisionCommand request, CancellationToken cancellationToken)
    {
        if (await work.Assistant.GetDecisionAsync(currentUser.RequiredId(), request.Id, cancellationToken) is not { } decision) return ApiResponse.NotFound(Messages.NotFound);

        work.Assistant.Remove(decision);
        await work.SaveChangesAsync(cancellationToken);
        return ApiResponse.Success(Messages.Deleted);
    }
}
