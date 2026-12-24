using MediatR;
using Meezan.Application.Common.Admin.Text;
using Meezan.Application.Common.Interfaces.ReadServices;
using Meezan.Application.Common.Models;
using Meezan.Application.Common.Text;

namespace Meezan.Application.Features.Shariah.Queries.GetAdminShariah;

public sealed class GetAdminShariahQueryHandler(IShariahAdminReadService shariah) : IRequestHandler<GetAdminShariahQuery, ApiResponse<AdminShariahDto>>
{
    public async Task<ApiResponse<AdminShariahDto>> Handle(GetAdminShariahQuery request, CancellationToken cancellationToken) =>
        await shariah.GetAsync(request.Ticker, cancellationToken) is { } found
            ? ApiResponse<AdminShariahDto>.Success(found, Messages.Done)
            : ApiResponse<AdminShariahDto>.NotFound(AdminMessages.StockUnknown);
}
