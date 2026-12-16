using Meezan.WebApi.Contracts.Assistant;
using Meezan.Application.Common.Interfaces.Assistant;
using Microsoft.AspNetCore.Mvc;

namespace Meezan.WebApi.Controllers.Public;

[ApiController]
[Route("api/public/assistant")]
public class AssistantRecommendController : ControllerBase
{
    private readonly IFundRecommendationService _recommender;

    public AssistantRecommendController(IFundRecommendationService recommender)
    {
        _recommender = recommender;
    }


    [HttpPost("recommend-funds")]
    public async Task<IActionResult> RecommendFunds([FromBody] RecommendFundsRequest req, CancellationToken ct)
    {
        var recommendations = await _recommender.RecommendAsync(
            req.Buckets ?? new List<string>(),
            req.HalalOnly,
            ct);

        return Ok(new { recommendations });
    }
}
