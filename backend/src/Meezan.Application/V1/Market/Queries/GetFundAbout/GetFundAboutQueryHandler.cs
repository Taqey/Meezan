using MediatR;
using Meezan.Application.Common.Models.Response;
using Meezan.Application.V1.Common.Text;
using Meezan.Application.V1.Contracts.Market;
using Meezan.Application.V1.Market.Helpers;
using Meezan.Application.V1.Market.ReadServices;

namespace Meezan.Application.V1.Market.Queries.GetFundAbout;

public sealed class GetFundAboutQueryHandler(IFundReadService funds) : IRequestHandler<GetFundAboutQuery, ApiResponse<FundAboutDto>>
{
    public async Task<ApiResponse<FundAboutDto>> Handle(GetFundAboutQuery request, CancellationToken cancellationToken)
    {
        var all = (await funds.GetAllAsync(cancellationToken)).ToDictionary(f => f.Code, StringComparer.OrdinalIgnoreCase);
        if (!all.TryGetValue(request.Code, out var fund)) return ApiResponse<FundAboutDto>.NotFound(Messages.FundUnknown);

        var (description, similar) = await funds.GetAboutAsync(fund.Code, cancellationToken);
        return ApiResponse<FundAboutDto>.Success(new([.. similar.Where(all.ContainsKey).Take(5).Select(code => all[code].ToPick())], description), Messages.Done);
    }
}
