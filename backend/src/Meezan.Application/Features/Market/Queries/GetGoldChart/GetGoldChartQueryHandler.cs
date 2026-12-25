using MediatR;
using Meezan.Application.Common.Interfaces.ReadServices;
using Meezan.Application.Common.Models;
using Meezan.Application.Common.Text;
using Meezan.Application.Features.Market.Queries.GetChart;
using Meezan.Domain.Enums.Stocks;
using Meezan.Domain.Services.Stocks;

namespace Meezan.Application.Features.Market.Queries.GetGoldChart;

public sealed class GetGoldChartQueryHandler(IPriceSeriesReadService prices) : IRequestHandler<GetGoldChartQuery, ApiResponse<ChartDto>>
{
    public async Task<ApiResponse<ChartDto>> Handle(GetGoldChartQuery request, CancellationToken cancellationToken)
    {
        var span = Enum.Parse<ChartSpan>(request.Range.ToString());
        if (await prices.GetSpanAsync(PriceSeriesKind.Gold, GoldSeries.Code, cancellationToken) is not { } known || !PriceChart.Offered(known.First, known.Previous, known.Last).Contains(span)) return ApiResponse<ChartDto>.NotFound(Messages.ChartRangeEmpty);

        var points = await prices.ReadAsync(PriceSeriesKind.Gold, GoldSeries.Code, PriceChart.From(span, known.Last), known.Last, cancellationToken);
        return PriceChart.Build(span, [.. points.Select(p => p.Day)], [.. points.Select(p => p.Price)]) is { } chart
            ? ApiResponse<ChartDto>.Success(new(request.Range, chart.ChangePct, chart.Low, chart.High, chart.Days, chart.Values), Messages.Done)
            : ApiResponse<ChartDto>.NotFound(Messages.ChartRangeEmpty);
    }
}
