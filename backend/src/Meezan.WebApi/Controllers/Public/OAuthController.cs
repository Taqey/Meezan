using MediatR;
using Meezan.Application.Common.Models.Dto;
using Meezan.Application.Features.Auth.Commands.ExchangeOAuthCode;
using Meezan.Application.Features.Auth.Commands.HandleOAuthCallback;
using Meezan.Application.Features.Auth.Commands.StartOAuth;
using Meezan.Application.Features.Auth.Dtos;
using Meezan.Application.Features.Auth.Queries.GetOAuthProviders;
using Meezan.WebApi.Contracts.Common;
using Meezan.WebApi.Contracts.OAuth;
using Meezan.WebApi.Extensions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace Meezan.WebApi.Controllers.Public;

/// <summary>
/// Manages external OAuth provider discovery, sign-in redirects, callbacks, and one-time code exchange.
/// </summary>
[ApiController]
[Route("api/auth/oauth")]
public class OAuthController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly ILogger<OAuthController> _logger;

    public OAuthController(
        IMediator mediator,
        ILogger<OAuthController> logger)
    {
        _mediator = mediator;
        _logger = logger;
    }

    /// <summary>
    /// Lists supported OAuth providers and whether each provider is configured.
    /// </summary>
    /// <param name="ct">Cancellation token.</param>
    /// <returns>Paginated list of OAuth provider availability entries.</returns>
    /// <response code="200">OAuth providers retrieved successfully.</response>
    [HttpGet("providers")]
    [ProducesResponseType(typeof(ApiHttpResponse<PaginationDto<OAuthProviderAvailabilityDto>>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiHttpResponse<PaginationDto<OAuthProviderAvailabilityDto>>>> Providers(
        CancellationToken ct)
    {
        var traceId = HttpContext?.TraceIdentifier ?? string.Empty;
        var items = await _mediator.Send(new GetOAuthProvidersQuery(), ct);
        var data = new PaginationDto<OAuthProviderAvailabilityDto>
        {
            TotalItems = items.Count,
            TotalPages = items.Count == 0 ? 0 : 1,
            Items = items
        };

        return Ok(new ApiHttpResponse<PaginationDto<OAuthProviderAvailabilityDto>>(
            Message: "OAuth providers retrieved successfully",
            TraceId: traceId,
            Data: data));
    }

    /// <summary>
    /// Starts an external OAuth authorization flow by redirecting the browser to the provider.
    /// </summary>
    /// <param name="provider">OAuth provider key (e.g., google).</param>
    /// <param name="returnUrl">Optional frontend callback URL after authentication.</param>
    /// <param name="ct">Cancellation token.</param>
    /// <returns>Redirect to the external OAuth provider authorization page.</returns>
    /// <response code="302">Redirected to the OAuth provider authorization URL.</response>
    /// <response code="400">Invalid provider or request parameters.</response>
    /// <response code="503">Requested OAuth provider is not configured.</response>
    [HttpGet("{provider}/start")]
    [EnableRateLimiting(WebApiPerformanceExtensions.AuthStrictRateLimitPolicy)]
    [ProducesResponseType(StatusCodes.Status302Found)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status503ServiceUnavailable)]
    public async Task<ActionResult> Start(
        string provider,
        [FromQuery] string? returnUrl,
        CancellationToken ct)
    {
        var traceId = HttpContext?.TraceIdentifier ?? string.Empty;
        var callbackUrl = $"{Request.Scheme}://{Request.Host}/api/auth/oauth/{provider.ToLowerInvariant()}/callback";
        var targetReturn = string.IsNullOrWhiteSpace(returnUrl)
            ? "https://meezan-beta-six.vercel.app/auth/callback"
            : returnUrl;

        var res = await _mediator.Send(new StartOAuthCommand(provider, callbackUrl, targetReturn), ct);
        if (!res.Ok || string.IsNullOrWhiteSpace(res.AuthorizationUrl))
        {
            _logger.LogWarning(
                "OAuth start failed | Provider={Provider} | StatusCode={StatusCode} | Reason={Reason} | TraceId={TraceId}",
                provider,
                res.StatusCode,
                res.ErrorMessage,
                traceId);

            return StatusCode(res.StatusCode, new ApiErrorResponse(res.ErrorMessage ?? "OAuth start failed.", traceId));
        }

        return Redirect(res.AuthorizationUrl);
    }

    /// <summary>
    /// Handles the external OAuth callback and redirects back to the frontend with a one-time exchange code.
    /// </summary>
    /// <param name="provider">OAuth provider key.</param>
    /// <param name="code">Authorization code returned by the provider.</param>
    /// <param name="state">Anti-CSRF state parameter returned by the provider.</param>
    /// <param name="error">Optional error string returned by the provider.</param>
    /// <param name="ct">Cancellation token.</param>
    /// <returns>Redirect back to the frontend callback URL.</returns>
    /// <response code="302">Redirected to the frontend callback URL.</response>
    /// <response code="400">OAuth callback failed, cancelled, or failed state verification.</response>
    [HttpGet("{provider}/callback")]
    [ProducesResponseType(StatusCodes.Status302Found)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult> Callback(
        string provider,
        [FromQuery] string? code,
        [FromQuery] string? state,
        [FromQuery] string? error,
        CancellationToken ct)
    {
        var traceId = HttpContext?.TraceIdentifier ?? string.Empty;
        if (!string.IsNullOrWhiteSpace(error) || string.IsNullOrWhiteSpace(code) || string.IsNullOrWhiteSpace(state))
        {
            _logger.LogWarning(
                "OAuth callback rejected | Provider={Provider} | Error={Error} | TraceId={TraceId}",
                provider,
                error,
                traceId);

            return BadRequest(new ApiErrorResponse("تم إلغاء تسجيل الدخول الخارجي أو فشل التحقق.", traceId));
        }

        var callbackUrl = $"{Request.Scheme}://{Request.Host}/api/auth/oauth/{provider.ToLowerInvariant()}/callback";
        var res = await _mediator.Send(new HandleOAuthCallbackCommand(provider, code, state, callbackUrl), ct);
        if (!res.Ok || string.IsNullOrWhiteSpace(res.RedirectUrl))
        {
            _logger.LogWarning(
                "OAuth callback processing failed | Provider={Provider} | Reason={Reason} | TraceId={TraceId}",
                provider,
                res.ErrorMessage,
                traceId);

            return BadRequest(new ApiErrorResponse(res.ErrorMessage ?? "OAuth callback failed.", traceId));
        }

        return Redirect(res.RedirectUrl);
    }

    /// <summary>
    /// Exchanges a short-lived one-time OAuth code for an authenticated Meezan session.
    /// </summary>
    /// <param name="req">Exchange code payload.</param>
    /// <param name="ct">Cancellation token.</param>
    /// <returns>Issued authentication session.</returns>
    /// <response code="200">OAuth code exchanged successfully.</response>
    /// <response code="401">Exchange code is expired or invalid.</response>
    [HttpPost("exchange")]
    [EnableRateLimiting(WebApiPerformanceExtensions.AuthStrictRateLimitPolicy)]
    [ProducesResponseType(typeof(ApiHttpResponse<AuthSessionResultDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<ApiHttpResponse<AuthSessionResultDto>>> Exchange(
        [FromBody] OAuthExchangeRequest req,
        CancellationToken ct)
    {
        var traceId = HttpContext?.TraceIdentifier ?? string.Empty;
        var session = await _mediator.Send(new ExchangeOAuthCodeCommand(req.Code), ct);
        if (session is null)
        {
            _logger.LogWarning("OAuth code exchange failed | TraceId={TraceId}", traceId);
            return Unauthorized(new ApiErrorResponse("انتهت صلاحية رمز المصادقة الخارجي أو غير صالح.", traceId));
        }

        return Ok(new ApiHttpResponse<AuthSessionResultDto>(
            Message: "OAuth session created successfully",
            TraceId: traceId,
            Data: session));
    }
}
