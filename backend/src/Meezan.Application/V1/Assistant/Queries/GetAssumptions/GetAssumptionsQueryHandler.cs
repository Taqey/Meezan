using MediatR;
using Meezan.Application.Common.Models.Response;
using Meezan.Application.V1.Assistant.ReadServices;
using Meezan.Application.V1.Common.Text;
using Meezan.Application.V1.Contracts.Assistant;

namespace Meezan.Application.V1.Assistant.Queries.GetAssumptions;

public sealed class GetAssumptionsQueryHandler(IAssumptionReadService assumptions) : IRequestHandler<GetAssumptionsQuery, ApiResponse<AssumptionsDto>>
{
    public async Task<ApiResponse<AssumptionsDto>> Handle(GetAssumptionsQuery request, CancellationToken cancellationToken)
    {
        var set = await assumptions.GetAsync(cancellationToken);
        return ApiResponse<AssumptionsDto>.Success(new(set.Inflation, set.ReferenceRate, set.Returns, set.Gold21, set.Gold24, set.GoldOn, set.GoldSource), Messages.Done);
    }
}
