using MediatR;
using Meezan.Application.Common;
using Meezan.Application.Common.Interfaces.ReadServices;
using Meezan.Application.Common.Interfaces.Security;
using Meezan.Application.Common.Models;
using Meezan.Application.Common.Text;
using Meezan.Application.Features.Savings.Common.Dtos;

namespace Meezan.Application.Features.Savings.Queries.GetSavings;

public sealed class GetSavingsQueryHandler(IMoneyReadService money, ICurrentUser currentUser) : IRequestHandler<GetSavingsQuery, ApiResponse<IReadOnlyList<SavingsDto>>>
{
    public async Task<ApiResponse<IReadOnlyList<SavingsDto>>> Handle(GetSavingsQuery request, CancellationToken cancellationToken) =>
        ApiResponse<IReadOnlyList<SavingsDto>>.Success(await money.GetSavingsAsync(currentUser.RequiredId(), cancellationToken), Messages.Done);
}
