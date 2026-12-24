using MediatR;
using Meezan.Application.Common.Models.Response;
using Meezan.Application.V1.Admin.Common.Text;
using Meezan.Application.V1.Admin.Shariah.ReadServices;
using Meezan.Application.V1.Common.Text;
using Meezan.Application.V1.Contracts.Admin;

namespace Meezan.Application.V1.Admin.Shariah.Queries.GetShariah;

public sealed class GetAdminShariahQueryHandler(IShariahAdminReadService shariah) : IRequestHandler<GetAdminShariahQuery, ApiResponse<AdminShariahDto>>
{
    public async Task<ApiResponse<AdminShariahDto>> Handle(GetAdminShariahQuery request, CancellationToken cancellationToken) =>
        await shariah.GetAsync(request.Ticker, cancellationToken) is { } found
            ? ApiResponse<AdminShariahDto>.Success(found, Messages.Done)
            : ApiResponse<AdminShariahDto>.NotFound(AdminMessages.StockUnknown);
}
