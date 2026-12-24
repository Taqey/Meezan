using MediatR;
using Meezan.Application.Common.Interfaces.ReadServices;
using Meezan.Application.Common.Models;
using Meezan.Application.Common.Text;
using Meezan.Application.Features.Market.Common.Helpers;

namespace Meezan.Application.Features.Stocks.Queries.GetSectorMedians;

public sealed class GetSectorMediansQueryHandler(IStockReadService stocks) : IRequestHandler<GetSectorMediansQuery, ApiResponse<SectorMediansDto>>
{
    public async Task<ApiResponse<SectorMediansDto>> Handle(GetSectorMediansQuery request, CancellationToken cancellationToken)
    {
        var all = await stocks.GetAllAsync(cancellationToken);
        if (all.FirstOrDefault(s => s.Ticker.Equals(request.Ticker, StringComparison.OrdinalIgnoreCase)) is not { SectorId: { } sectorId }) return ApiResponse<SectorMediansDto>.NotFound(Messages.StockUnknown);

        var name = (await stocks.GetSectorsAsync(cancellationToken)).First(s => s.Id == sectorId).Name;
        var peers = all.Where(s => s.SectorId == sectorId).ToList();
        return ApiResponse<SectorMediansDto>.Success(new(name, peers.Count, MarketMath.Median(peers.Select(s => s.Pe)), MarketMath.Median(peers.Select(s => s.Peg)), MarketMath.Median(peers.Select(s => s.Pb))), Messages.Done);
    }
}
