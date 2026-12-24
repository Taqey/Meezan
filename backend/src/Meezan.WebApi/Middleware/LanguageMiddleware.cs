using System.Globalization;

namespace Meezan.WebApi.Middleware;

/// <summary>Arabic unless the first language asked for is English. Only texts change: numbers and dates stay invariant.</summary>
public sealed class LanguageMiddleware(RequestDelegate next)
{
    private static readonly CultureInfo Arabic = CultureInfo.GetCultureInfo("ar");
    private static readonly CultureInfo English = CultureInfo.GetCultureInfo("en");

    public Task InvokeAsync(HttpContext http)
    {
        var isEnglish = http.Request.Headers.AcceptLanguage.ToString().TrimStart().StartsWith("en", StringComparison.OrdinalIgnoreCase);
        CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
        CultureInfo.CurrentUICulture = isEnglish ? English : Arabic;
        http.Response.Headers.ContentLanguage = isEnglish ? "en" : "ar";
        return next(http);
    }
}
