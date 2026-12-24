using MediatR;
using Meezan.Application.Common;
using Meezan.Application.Common.Interfaces.Repositories;
using Meezan.Application.Common.Interfaces.Security;
using Meezan.Application.Common.Models;
using Meezan.Application.Common.Money;
using Meezan.Application.Common.Text;
using Meezan.Application.Features.Commitments.Common.Helpers;
using Meezan.Domain.Entities.Money;

namespace Meezan.Application.Features.Commitments.Commands.AddCommitment;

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
