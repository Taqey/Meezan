using MediatR;
using Meezan.Application.Common.Interfaces.Persistence.V1;
using Meezan.Application.Common.Interfaces.Security;
using Meezan.Application.Common.Models.Response;
using Meezan.Application.V1.Common;
using Meezan.Application.V1.Common.Text;
using Meezan.Application.V1.Contracts.Common;
using Meezan.Application.V1.Money.Helpers;
using Meezan.Domain.Money;

namespace Meezan.Application.V1.Money.Commands.AddCommitment;

public sealed class AddCommitmentCommandHandler(IUnitOfWork work, ICurrentUser currentUser, TimeProvider time) : IRequestHandler<AddCommitmentCommand, ApiResponse<IdDto>>
{
    public async Task<ApiResponse<IdDto>> Handle(AddCommitmentCommand request, CancellationToken cancellationToken)
    {
        var (userId, today, now) = (currentUser.RequiredId(), time.CairoToday(), time.UtcNow());
        var month = (await work.Money.GetPictureAsync(userId, today, cancellationToken)).Period.Start;
        var commitment = Commitment.Create(userId, request.Body.ToTerms(), month, now);
        work.Commitments.Add(commitment);
        if (request.Body.PaidThisMonth is true) work.Commitments.Add(CommitmentWrites.PayOnAdding(commitment, month, today, now));
        await work.SaveChangesAsync(cancellationToken);
        return ApiResponse<IdDto>.Success(new(commitment.Id), Messages.Saved);
    }
}
