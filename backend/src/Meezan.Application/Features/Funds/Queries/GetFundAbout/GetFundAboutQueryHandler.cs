using MediatR;
using Meezan.Application.Common.Interfaces.ReadServices;
using Meezan.Application.Common.Models;
using Meezan.Application.Common.Text;
using Meezan.Application.Features.Funds.Common.Helpers;

namespace Meezan.Application.Features.Funds.Queries.GetFundAbout;

public sealed class GetFundAboutQueryHandler(IFundReadService funds) : IRequestHandler<GetFundAboutQuery, ApiResponse<FundAboutDto>>
{
    public async Task<ApiResponse<FundAboutDto>> Handle(GetFundAboutQuery request, CancellationToken cancellationToken)
    {
        var all = await funds.GetAllAsync(cancellationToken);
        if (all.FirstOrDefault(f => f.Code.Equals(request.Code, StringComparison.OrdinalIgnoreCase)) is not { } fund) return ApiResponse<FundAboutDto>.NotFound(Messages.FundUnknown);

        var text = await funds.GetAboutAsync(fund.Code, cancellationToken);
        return ApiResponse<FundAboutDto>.Success(new(text.Limits, text.Rules, text.Documents, [.. all.LikeThis(fund).Take(5).Select(f => f.ToPick())], text.Description), Messages.Done);
    }
}
