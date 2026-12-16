using Meezan.Application.Common.Interfaces.Admin;
using Meezan.WebApi.Common;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Meezan.WebApi.Controllers.Admin;

[ApiController]
[Route("api/admin/market-data")]
[Authorize(Roles = "Admin")]
public class AdminShariahOverridesController : ControllerBase
{
    private readonly IShariahAdminService _service;

    public AdminShariahOverridesController(IShariahAdminService service)
    {
        _service = service;
    }

    [HttpGet("{ticker}/shariah-overrides")]
    [ProducesResponseType(typeof(ShariahOverridesDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetShariahOverrides(
        [FromRoute] string ticker,
        CancellationToken cancellationToken)
    {
        var result = await _service.GetOverridesAsync(ticker, cancellationToken);
        return result.ToActionResult();
    }

    [HttpPatch("{ticker}/shariah-overrides")]
    [ProducesResponseType(typeof(ShariahOverridesDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> SaveShariahOverrides(
        [FromRoute] string ticker,
        [FromBody] SaveShariahOverridesRequest request,
        CancellationToken cancellationToken)
    {
        var result = await _service.SaveOverridesAsync(ticker, request, cancellationToken);
        return result.ToActionResult();
    }

    [HttpDelete("{ticker}/shariah-overrides/{fieldName}")]
    [ProducesResponseType(typeof(ShariahOverridesDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> ResetShariahOverride(
        [FromRoute] string ticker,
        [FromRoute] string fieldName,
        CancellationToken cancellationToken)
    {
        var result = await _service.ResetOverrideAsync(ticker, fieldName, cancellationToken);
        return result.ToActionResult();
    }
}
