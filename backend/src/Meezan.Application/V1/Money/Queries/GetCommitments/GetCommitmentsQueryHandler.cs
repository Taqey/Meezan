using Meezan.Application.V1.Money.Helpers;
using MediatR;
using Meezan.Application.Common.Interfaces.Security;
using Meezan.Application.Common.Models.Response;
using Meezan.Application.V1.Common;
using Meezan.Application.V1.Common.Text;
using Meezan.Application.V1.Contracts.Money;
using Meezan.Application.V1.Money.ReadServices;
using Meezan.Domain.Money.Rules.Facts;

namespace Meezan.Application.V1.Money.Queries.GetCommitments;

public sealed class GetCommitmentsQueryHandler(IMoneyReadService money, ICurrentUser currentUser, TimeProvider time) : IRequestHandler<GetCommitmentsQuery, ApiResponse<CommitmentsDto>>
{
    public async Task<ApiResponse<CommitmentsDto>> Handle(GetCommitmentsQuery request, CancellationToken cancellationToken) =>
        ApiResponse<CommitmentsDto>.Success(MoneyPicture.From(await money.GetFactsAsync(currentUser.RequiredId(), time.CairoToday(), cancellationToken)).ToCommitmentsDto(), Messages.Done);
}
