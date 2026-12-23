using MediatR;
using Meezan.Application.Common.Interfaces.Security;
using Meezan.Application.Common.Models.Response;
using Meezan.Application.V1.Common;
using Meezan.Application.V1.Common.Text;
using Meezan.Application.V1.Contracts.Money;
using Meezan.Application.V1.Money.Helpers;
using Meezan.Application.V1.Money.ReadServices;
using Meezan.Domain.Money.Rules.Facts;

namespace Meezan.Application.V1.Money.Queries.GetSetup;

public sealed class GetSetupQueryHandler(IMoneyReadService money, ICurrentUser currentUser, TimeProvider time) : IRequestHandler<GetSetupQuery, ApiResponse<MoneySetupDto>>
{
    public async Task<ApiResponse<MoneySetupDto>> Handle(GetSetupQuery request, CancellationToken cancellationToken) =>
        ApiResponse<MoneySetupDto>.Success(MoneyPicture.From(await money.GetFactsAsync(currentUser.RequiredId(), time.CairoToday(), cancellationToken)).ToSetupDto(), Messages.Done);
}
