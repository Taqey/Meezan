using MediatR;
using Meezan.Application.Common;
using Meezan.Application.Common.Interfaces.ReadServices;
using Meezan.Application.Common.Interfaces.Security;
using Meezan.Application.Common.Models;
using Meezan.Application.Common.Money;
using Meezan.Application.Common.Text;
using Meezan.Application.Features.Income.Common.Dtos;
using Meezan.Domain.Services.MoneyFacts;

namespace Meezan.Application.Features.Income.Queries.GetSetup;

public sealed class GetSetupQueryHandler(IMoneyReadService money, ICurrentUser currentUser, TimeProvider time) : IRequestHandler<GetSetupQuery, ApiResponse<MoneySetupDto>>
{
    public async Task<ApiResponse<MoneySetupDto>> Handle(GetSetupQuery request, CancellationToken cancellationToken) =>
        ApiResponse<MoneySetupDto>.Success(MoneyPicture.From(await money.GetFactsAsync(currentUser.RequiredId(), time.CairoToday(), cancellationToken)).ToSetupDto(), Messages.Done);
}
