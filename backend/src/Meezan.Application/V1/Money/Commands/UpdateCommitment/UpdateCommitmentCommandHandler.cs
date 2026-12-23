using MediatR;
using Meezan.Application.Common.Interfaces.Persistence.V1;
using Meezan.Application.Common.Interfaces.Security;
using Meezan.Application.Common.Models.Response;
using Meezan.Application.V1.Common;
using Meezan.Application.V1.Common.Text;
using Meezan.Application.V1.Contracts.Common;
using Meezan.Application.V1.Money.Helpers;

namespace Meezan.Application.V1.Money.Commands.UpdateCommitment;

public sealed class UpdateCommitmentCommandHandler(IUnitOfWork work, ICurrentUser currentUser, TimeProvider time) : IRequestHandler<UpdateCommitmentCommand, ApiResponse<IdDto>>
{
    public async Task<ApiResponse<IdDto>> Handle(UpdateCommitmentCommand request, CancellationToken cancellationToken)
    {
        var userId = currentUser.RequiredId();
        if (await work.Commitments.GetAsync(userId, request.Id, cancellationToken) is not { } commitment) return ApiResponse<IdDto>.NotFound(Messages.NotFound);

        commitment.Edit(request.Body.ToTerms(), (await work.Money.GetPictureAsync(userId, time.CairoToday(), cancellationToken)).Period.Start);
        await work.SaveChangesAsync(cancellationToken);
        return ApiResponse<IdDto>.Success(new(commitment.Id), Messages.Saved);
    }
}
