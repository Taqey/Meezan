using MediatR;
using Meezan.Application.Common.Interfaces.ReadServices;
using Meezan.Application.Common.Models;
using Meezan.Application.Common.Text;
using Meezan.Application.Features.Watchlist.Common.Dtos;
using Meezan.Domain.Enums.Stocks;
using Meezan.Domain.Services.Stocks;

namespace Meezan.Application.Features.Market.Queries.GetChart;

public sealed class GetChartQueryHandler(IPriceSeriesReadService prices, IStockEventReadService events) : IRequestHandler<GetChartQuery, ApiResponse<ChartDto>>
{
    public async Task<ApiResponse<ChartDto>> Handle(GetChartQuery request, CancellationToken cancellationToken)
    {
        var kind = request.Kind == FavouriteKind.Stock ? PriceSeriesKind.Stock : PriceSeriesKind.Fund;
        var code = request.Code.ToUpperInvariant();
        var span = Enum.Parse<ChartSpan>(request.Range.ToString());
        if (await prices.GetSpanAsync(kind, code, cancellationToken) is not { } known || !PriceChart.Offered(known.First, known.Previous, known.Last).Contains(span)) return ApiResponse<ChartDto>.NotFound(Messages.ChartRangeEmpty);

        var points = await prices.ReadAsync(kind, code, PriceChart.From(span, known.Last), known.Last, cancellationToken);
        var chart = PriceChart.Build(span, [.. points.Select(p => p.Day)], [.. points.Select(p => p.Price)]);
        if (chart is null) return ApiResponse<ChartDto>.NotFound(Messages.ChartRangeEmpty);

        var happened = kind == PriceSeriesKind.Stock ? await events.ReadAsync(code, chart.Days[0], chart.Days[^1], cancellationToken) : [];
        List<ChartEventDto>? marks = happened.Count == 0 ? null : [.. happened.Select(x => new ChartEventDto(x.Day, x.Kind, x.Amount, x.Ratio, x.IsApproximate ? true : null))];
        return ApiResponse<ChartDto>.Success(new(request.Range, chart.ChangePct, chart.Low, chart.High, chart.Days, chart.Values, marks), Messages.Done);
    }
}
