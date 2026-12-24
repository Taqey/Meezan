using Meezan.Application.Common.Interfaces.Security;
using System.Security.Claims;

namespace Meezan.WebApi.Security;

public class CurrentUser : ICurrentUser
{
    private readonly IHttpContextAccessor _httpContextAccessor;

    public CurrentUser(IHttpContextAccessor httpContextAccessor)
    {
        _httpContextAccessor = httpContextAccessor;
    }

    public string? UserId =>
        _httpContextAccessor.HttpContext?.User?.FindFirstValue(ClaimTypes.NameIdentifier)
        ?? _httpContextAccessor.HttpContext?.User?.FindFirstValue("sub");

    public string? UserName =>
        _httpContextAccessor.HttpContext?.User?.Identity?.Name
        ?? (_httpContextAccessor.HttpContext?.User?.Identity?.IsAuthenticated == true ? "admin" : null);

    public Guid? SessionId =>
        Guid.TryParse(_httpContextAccessor.HttpContext?.User?.FindFirstValue("sid"), out var id) ? id : null;

    public bool IsAuthenticated =>
        _httpContextAccessor.HttpContext?.User?.Identity?.IsAuthenticated ?? false;
}
