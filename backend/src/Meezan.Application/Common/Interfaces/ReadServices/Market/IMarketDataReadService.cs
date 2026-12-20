using Meezan.Application.Common.Models.Response;
using Meezan.Application.Features.Scraping.DTOs;

namespace Meezan.Application.Common.Interfaces.ReadServices.Market;

public interface IMarketDataReadService
{
    Task<ApiResponse<MarketDataDto>> GetMarketDataAsync(string ticker, CancellationToken cancellationToken = default);
}
