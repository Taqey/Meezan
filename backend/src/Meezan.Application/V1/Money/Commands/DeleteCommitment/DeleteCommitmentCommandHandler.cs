using MediatR;
using Meezan.Application.Common.Interfaces.Persistence.V1;
using Meezan.Application.Common.Interfaces.Security;
using Meezan.Application.Common.Models.Response;
using Meezan.Application.V1.Common;
using Meezan.Application.V1.Common.Text;

namespace Meezan.Application.V1.Money.Commands.DeleteCommitment;

public sealed class DeleteCommitmentCommandHandler(IUnitOfWork work, ICurrentUser currentUser, TimeProvider time) : IRequestHandler<DeleteCommitmentCommand, ApiResponse>
{
    public async Task<ApiResponse> Handle(DeleteCommitmentCommand request, CancellationToken cancellationToken)
    {
        if (await work.Commitments.GetAsync(currentUser.RequiredId(), request.Id, cancellationToken) is not { } commitment) return ApiResponse.NotFound(Messages.NotFound);

        commitment.Remove(time.UtcNow());
        await work.SaveChangesAsync(cancellationToken);
        return ApiResponse.Success(Messages.Deleted);
    }
}
