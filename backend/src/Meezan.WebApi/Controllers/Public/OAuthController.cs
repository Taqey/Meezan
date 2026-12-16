using Meezan.Infrastructure.Identity;
using Meezan.WebApi.Extensions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace Meezan.WebApi.Controllers.Public;

[ApiController]
[Route("api/auth/oauth")]
public class OAuthController : ControllerBase
{
    private readonly IOAuthProviderService _oauth;

    public OAuthController(IOAuthProviderService oauth)
    {
        _oauth = oauth;
    }

    public sealed record OAuthExchangeRequest(string Code);

    [HttpGet("providers")]
    public IActionResult Providers()
        => Ok(_oauth.GetProviders());

    [HttpGet("{provider}/start")]
    [EnableRateLimiting(WebApiPerformanceExtensions.AuthStrictRateLimitPolicy)]
    public IActionResult Start(string provider, [FromQuery] string? returnUrl)
    {
        var callbackUrl = $"{Request.Scheme}://{Request.Host}/api/auth/oauth/{provider.ToLowerInvariant()}/callback";
        var targetReturn = string.IsNullOrWhiteSpace(returnUrl)
            ? "https://meezan-beta-six.vercel.app/auth/callback"
            : returnUrl;

        var res = _oauth.Start(provider, callbackUrl, targetReturn);
        if (!res.Ok || string.IsNullOrWhiteSpace(res.AuthorizationUrl))
            return StatusCode(res.StatusCode, new { message = res.ErrorMessage });

        return Redirect(res.AuthorizationUrl);
    }

    [HttpGet("{provider}/callback")]
    public async Task<IActionResult> Callback(
        string provider,
        [FromQuery] string? code,
        [FromQuery] string? state,
        [FromQuery] string? error,
        CancellationToken ct)
    {
        if (!string.IsNullOrWhiteSpace(error) || string.IsNullOrWhiteSpace(code) || string.IsNullOrWhiteSpace(state))
            return BadRequest(new { message = "تم إلغاء تسجيل الدخول الخارجي أو فشل التحقق." });

        var callbackUrl = $"{Request.Scheme}://{Request.Host}/api/auth/oauth/{provider.ToLowerInvariant()}/callback";
        var res = await _oauth.HandleCallbackAsync(provider, code, state, callbackUrl, ct);
        if (!res.Ok || string.IsNullOrWhiteSpace(res.RedirectUrl))
            return BadRequest(new { message = res.ErrorMessage });

        return Redirect(res.RedirectUrl);
    }

    [HttpPost("exchange")]
    [EnableRateLimiting(WebApiPerformanceExtensions.AuthStrictRateLimitPolicy)]
    public async Task<IActionResult> Exchange([FromBody] OAuthExchangeRequest req, CancellationToken ct)
    {
        var session = await _oauth.ExchangeAsync(req.Code, ct);
        if (session is null)
            return Unauthorized(new { message = "انتهت صلاحية رمز المصادقة الخارجي أو غير صالح." });

        return Ok(session);
    }
}
