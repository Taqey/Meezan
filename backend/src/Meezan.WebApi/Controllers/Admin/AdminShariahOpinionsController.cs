using Meezan.Application.Common.Interfaces.Admin;
using Meezan.WebApi.Common;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Meezan.WebApi.Controllers.Admin;

[ApiController]
[Route("api/admin/shariah")]
[Authorize(Roles = "Admin")]
public class AdminShariahOpinionsController : ControllerBase
{
    private readonly IShariahAdminService _service;

    public AdminShariahOpinionsController(IShariahAdminService service)
    {
        _service = service;
    }

    [HttpGet("{ticker}/opinions")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetOpinions(string ticker, CancellationToken ct)
    {
        var result = await _service.GetOpinionsAsync(ticker, ct);
        return result.ToActionResult();
    }

    public sealed record UpsertOpinionRequest(string SourceKey, string? Status, decimal? Percentage, string? Note);

    [HttpPut("{ticker}/opinions")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> UpsertOpinion(string ticker, [FromBody] UpsertOpinionRequest request, CancellationToken ct)
    {
        var result = await _service.UpsertOpinionAsync(ticker, request.SourceKey, request.Status, request.Percentage, request.Note, ct);
        return result.ToActionResult();
    }
}
