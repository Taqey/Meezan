using Meezan.Application.Common.Interfaces.Admin;
using Meezan.WebApi.Common;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Meezan.WebApi.Controllers.Admin;

[ApiController]
[Route("api/admin/market-data")]
[Authorize(Roles = "Admin")]
public class AdminMarketDataController : ControllerBase
{
    private readonly IMarketDataAdminService _service;

    public AdminMarketDataController(IMarketDataAdminService service)
    {
        _service = service;
    }

    [HttpGet("stocks")]
    [ProducesResponseType(typeof(IReadOnlyList<AdminStockLookupItem>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAllStocksForLookup(CancellationToken cancellationToken)
        => Ok(await _service.GetAllStocksForLookupAsync(cancellationToken));

    [HttpGet("data-status")]
    [ProducesResponseType(typeof(IReadOnlyList<StockDataStatusItem>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAllDataStatuses(CancellationToken cancellationToken)
        => Ok(await _service.GetAllDataStatusesAsync(cancellationToken));

    [HttpPatch("{ticker}/data-status")]
    [ProducesResponseType(typeof(StockDataStatusItem), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> UpdateDataStatus(
        [FromRoute] string ticker,
        [FromBody] UpdateDataStatusRequest request,
        CancellationToken cancellationToken)
    {
        var result = await _service.UpdateDataStatusAsync(ticker, request.DataStatus, cancellationToken);
        return result.ToActionResult();
    }

    [HttpPatch("{ticker}")]
    [ProducesResponseType(typeof(ManualMarketDataUpdateResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> UpdateMarketData(
        [FromRoute] string ticker,
        [FromBody] ManualMarketDataUpdateRequest request,
        CancellationToken cancellationToken)
    {
        var result = await _service.UpdateMarketDataAsync(ticker, request, cancellationToken);
        return result.ToActionResult();
    }
}
