using MediatR;
using Meezan.Application.Features.Search.Queries.GlobalSearch;
using Microsoft.AspNetCore.Mvc;

namespace Meezan.WebApi.Controllers.Public;

[ApiController]
[Route("api/public/search")]
public class PublicSearchController : ControllerBase
{
    private readonly ISender _sender;

    public PublicSearchController(ISender sender)
    {
        _sender = sender;
    }

    [HttpGet]
    public async Task<IActionResult> Search([FromQuery] string? q, CancellationToken ct)
    {
        var result = await _sender.Send(new GlobalSearchQuery(q), ct);
        return Ok(result.Value);
    }
}
