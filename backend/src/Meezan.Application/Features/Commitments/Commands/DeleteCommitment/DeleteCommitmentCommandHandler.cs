using MediatR;
using Meezan.Application.Common;
using Meezan.Application.Common.Interfaces.Repositories;
using Meezan.Application.Common.Interfaces.Security;
using Meezan.Application.Common.Models;
using Meezan.Application.Common.Text;

namespace Meezan.Application.Features.Commitments.Commands.DeleteCommitment;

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
