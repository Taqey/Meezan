using MediatR;
using Meezan.Application.Common.Interfaces.Security;
using Meezan.Application.Common.Models.Response;
using Meezan.Application.V1.Common;
using Meezan.Application.V1.Common.Text;
using Meezan.Application.V1.Contracts.Money;
using Meezan.Application.V1.Money.ReadServices;

namespace Meezan.Application.V1.Money.Queries.GetSavings;

public sealed class GetSavingsQueryHandler(IMoneyReadService money, ICurrentUser currentUser) : IRequestHandler<GetSavingsQuery, ApiResponse<IReadOnlyList<SavingsDto>>>
{
    public async Task<ApiResponse<IReadOnlyList<SavingsDto>>> Handle(GetSavingsQuery request, CancellationToken cancellationToken) =>
        ApiResponse<IReadOnlyList<SavingsDto>>.Success(await money.GetSavingsAsync(currentUser.RequiredId(), cancellationToken), Messages.Done);
}
