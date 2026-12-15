using Meezan.WebApi.Extensions;
using Microsoft.AspNetCore.Http;

namespace Meezan.Infrastructure.Tests.Security;

public class LoadTestRateLimitBypassTests
{
    [Fact]
    public void IsValidLoadTestBypass_ReturnsTrue_WhenSecretMatchesHeader()
    {
        var context = new DefaultHttpContext();
        context.Request.Headers[WebApiPerformanceExtensions.LoadTestBypassHeader] = "super-secret-load-test-key";

        var result = WebApiPerformanceExtensions.IsValidLoadTestBypass(context, "super-secret-load-test-key");

        Assert.True(result);
    }

    [Fact]
    public void IsValidLoadTestBypass_ReturnsFalse_WhenHeaderIsWrong()
    {
        var context = new DefaultHttpContext();
        context.Request.Headers[WebApiPerformanceExtensions.LoadTestBypassHeader] = "wrong-secret";

        var result = WebApiPerformanceExtensions.IsValidLoadTestBypass(context, "super-secret-load-test-key");

        Assert.False(result);
    }

    [Fact]
    public void IsValidLoadTestBypass_ReturnsFalse_WhenHeaderIsMissing()
    {
        var context = new DefaultHttpContext();

        var result = WebApiPerformanceExtensions.IsValidLoadTestBypass(context, "super-secret-load-test-key");

        Assert.False(result);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void IsValidLoadTestBypass_ReturnsFalse_WhenConfiguredSecretIsDisabled(string? configuredSecret)
    {
        var context = new DefaultHttpContext();
        context.Request.Headers[WebApiPerformanceExtensions.LoadTestBypassHeader] = "anything";

        var result = WebApiPerformanceExtensions.IsValidLoadTestBypass(context, configuredSecret);

        Assert.False(result);
    }
}
