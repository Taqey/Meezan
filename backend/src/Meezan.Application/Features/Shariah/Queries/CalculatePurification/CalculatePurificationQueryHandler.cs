using MediatR;
using Meezan.Application.Common.Interfaces.ReadServices;
using Meezan.Application.Common.Models;
using Meezan.Application.Common.Text;
using Meezan.Domain.Enums.Shariah;
using Meezan.Domain.Services.Shariah;

namespace Meezan.Application.Features.Shariah.Queries.CalculatePurification;

public sealed class CalculatePurificationQueryHandler(IStockReadService stocks) : IRequestHandler<CalculatePurificationQuery, ApiResponse<PurificationDto>>
{
    public async Task<ApiResponse<PurificationDto>> Handle(CalculatePurificationQuery request, CancellationToken cancellationToken)
    {
        var body = request.Body;
        if (await stocks.GetPurificationRatesAsync(body.Ticker, cancellationToken) is not { } rates) return ApiResponse<PurificationDto>.NotFound(Messages.StockUnknown);

        decimal? rate = body.Method switch { PurificationMethod.Musaffa => rates.Musaffa, PurificationMethod.Sp => rates.Sp, PurificationMethod.Faisal => rates.Faisal, _ => null };
        var result = Purification.Calculate(new(body.Method, rate, body.Dividends, body.CapitalGain, body.Shares, body.DaysHeld, rates.AaoifiPerShare));
        return ApiResponse<PurificationDto>.Success(new(result.Amount, result.Missing, rate), Messages.Done);
    }
}
