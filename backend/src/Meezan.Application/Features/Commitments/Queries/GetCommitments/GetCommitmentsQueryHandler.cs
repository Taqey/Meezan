using MediatR;
using Meezan.Application.Common;
using Meezan.Application.Common.Interfaces.ReadServices;
using Meezan.Application.Common.Interfaces.Security;
using Meezan.Application.Common.Models;
using Meezan.Application.Common.Text;
using Meezan.Application.Features.Commitments.Common.Dtos;
using Meezan.Application.Features.Commitments.Common.Helpers;
using Meezan.Domain.Services.MoneyFacts;

namespace Meezan.Application.Features.Commitments.Queries.GetCommitments;

public sealed class GetCommitmentsQueryHandler(IMoneyReadService money, ICurrentUser currentUser, TimeProvider time) : IRequestHandler<GetCommitmentsQuery, ApiResponse<CommitmentsDto>>
{
    public async Task<ApiResponse<CommitmentsDto>> Handle(GetCommitmentsQuery request, CancellationToken cancellationToken) =>
        ApiResponse<CommitmentsDto>.Success(MoneyPicture.From(await money.GetFactsAsync(currentUser.RequiredId(), time.CairoToday(), cancellationToken)).ToCommitmentsDto(), Messages.Done);
}
