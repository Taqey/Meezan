using MediatR;
using Meezan.Application.Common.Interfaces.ReadServices;
using Meezan.Application.Common.Models;
using Meezan.Application.Common.Text;

namespace Meezan.Application.Features.Settings.Queries.GetAssumptions;

public sealed class GetAssumptionsQueryHandler(IAssumptionReadService assumptions) : IRequestHandler<GetAssumptionsQuery, ApiResponse<AssumptionsDto>>
{
    public async Task<ApiResponse<AssumptionsDto>> Handle(GetAssumptionsQuery request, CancellationToken cancellationToken)
    {
        var set = await assumptions.GetAsync(cancellationToken);
        return ApiResponse<AssumptionsDto>.Success(new(set.Inflation, set.ReferenceRate, set.Returns, ToolRates.Of(set), set.Gold21, set.Gold24, set.GoldOn, set.GoldSource, set.GoldBuy21, set.GoldAt), Messages.Done);
    }
}
