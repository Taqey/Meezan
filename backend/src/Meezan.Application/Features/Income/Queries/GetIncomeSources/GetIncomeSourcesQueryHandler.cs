using MediatR;
using Meezan.Application.Common;
using Meezan.Application.Common.Interfaces.ReadServices;
using Meezan.Application.Common.Interfaces.Security;
using Meezan.Application.Common.Models;
using Meezan.Application.Common.Text;
using Meezan.Application.Features.Income.Common.Dtos;

namespace Meezan.Application.Features.Income.Queries.GetIncomeSources;

public sealed class GetIncomeSourcesQueryHandler(IMoneyReadService money, ICurrentUser currentUser, TimeProvider time) : IRequestHandler<GetIncomeSourcesQuery, ApiResponse<IReadOnlyList<IncomeSourceDto>>>
{
    public async Task<ApiResponse<IReadOnlyList<IncomeSourceDto>>> Handle(GetIncomeSourcesQuery request, CancellationToken cancellationToken)
    {
        var facts = await money.GetFactsAsync(currentUser.RequiredId(), time.CairoToday(), cancellationToken);
        return ApiResponse<IReadOnlyList<IncomeSourceDto>>.Success([.. facts.Income.Select(i => new IncomeSourceDto(i.Kind, i.UsualAmount ?? 0, i.FromDay, i.ToDay))], Messages.Done);
    }
}
