using MediatR;
using Meezan.Application.Common.Interfaces.Persistence.V1;
using Meezan.Application.Common.Interfaces.Security;
using Meezan.Application.Common.Models.Response;
using Meezan.Application.V1.Common;
using Meezan.Application.V1.Common.Text;
using Meezan.Application.V1.Contracts.Money;
using Meezan.Application.V1.Money.Helpers;

namespace Meezan.Application.V1.Money.Commands.PayCommitment;

public sealed class PayCommitmentCommandHandler(IUnitOfWork work, ICurrentUser currentUser, TimeProvider time) : IRequestHandler<PayCommitmentCommand, ApiResponse<MoneyWriteResultDto>>
{
    public async Task<ApiResponse<MoneyWriteResultDto>> Handle(PayCommitmentCommand request, CancellationToken cancellationToken)
    {
        var (userId, today, now) = (currentUser.RequiredId(), time.CairoToday(), time.UtcNow());
        if (await work.Commitments.GetAsync(userId, request.Id, cancellationToken) is not { } commitment) return ApiResponse<MoneyWriteResultDto>.NotFound(Messages.NotFound);

        var before = await work.Money.GetPictureAsync(userId, today, cancellationToken);
        var picture = before.Commitments.FirstOrDefault(c => c.Fact.Id == commitment.Id);
        if (picture is { IsPaid: true }) return ApiResponse<MoneyWriteResultDto>.Success(MoneyWrites.Result(before, before), Messages.CommitmentPaid);
        if (picture is null or { IsFinished: true }) return ApiResponse<MoneyWriteResultDto>.Conflict(Messages.CommitmentFinished);

        work.Commitments.Add(CommitmentWrites.Pay(commitment, picture.ReservedSoFar, before.Period.Start, today, now));
        await work.SaveChangesAsync(cancellationToken);
        return ApiResponse<MoneyWriteResultDto>.Success(MoneyWrites.Result(before, await work.Money.GetPictureAsync(userId, today, cancellationToken)), Messages.CommitmentPaid);
    }
}
