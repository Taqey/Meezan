using Meezan.V1.Tests.Support;
using Meezan.WebApi.HostingV1;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.Configuration;

namespace Meezan.V1.Tests.Guards;

public sealed class RequiredSettingsTests
{
    public static TheoryData<string> Names => [.. RequiredSettings.Names];

    [Theory]
    [MemberData(nameof(Names))]
    public void A_missing_setting_is_named(string name)
    {
        var message = Assert.Throws<InvalidOperationException>(() => RequiredSettings.Check(All(without: name))).Message;
        Assert.Contains(name, message);
        Assert.EndsWith($"are missing: {name}. See docs/deploy.md.", message);
        Assert.DoesNotContain("secret-value", message);
    }

    [Fact]
    public void Everything_missing_is_named_at_once()
    {
        var message = Assert.Throws<InvalidOperationException>(() => RequiredSettings.Check(new ConfigurationManager())).Message;
        Assert.All(RequiredSettings.Names, name => Assert.Contains(name, message));
    }

    [Theory]
    [InlineData("c2hvcnQ=")]
    [InlineData("not base64 at all, secret-value")]
    public void A_weak_signing_key_is_refused_without_showing_it(string key)
    {
        var settings = All();
        settings["Session:SigningKey"] = key;
        var message = Assert.Throws<InvalidOperationException>(() => RequiredSettings.Check(settings)).Message;
        Assert.Contains("Session:SigningKey", message);
        Assert.DoesNotContain(key, message);
    }

    [Fact]
    public void A_complete_set_is_accepted_and_no_redis_must_be_said_out_loud()
    {
        var settings = All();
        settings["MeezanStorage:Redis"] = "none";
        RequiredSettings.Check(settings);
        Assert.Equal(string.Empty, settings["MeezanStorage:Redis"]);
        Assert.Equal(["https://example.test"], RequiredSettings.ReadOrigins(settings));
    }

    [Fact]
    public void The_production_host_does_not_start_without_them()
    {
        using var host = new WebApplicationFactory<Program>().WithWebHostBuilder(builder =>
        {
            builder.UseEnvironment("Production");
            foreach (var name in RequiredSettings.Names) builder.UseSetting(name, "");
        });
        Assert.Contains("Session:SigningKey", Assert.ThrowsAny<Exception>(() => host.CreateClient()).ToString());
    }

    [Fact]
    public void The_guide_lists_every_name()
    {
        var guide = File.ReadAllText(Path.Combine(Repository.Root, "docs", "deploy.md"));
        Assert.All(RequiredSettings.Names, name => Assert.Contains($"`{name.Replace(":", "__")}`", guide));
    }

    private static ConfigurationManager All(string? without = null)
    {
        var settings = new ConfigurationManager();
        foreach (var name in RequiredSettings.Names.Where(name => name != without && name != RequiredSettings.Origins)) settings[name] = "secret-value";
        if (without != RequiredSettings.Origins) settings[RequiredSettings.Origins + ":0"] = "https://example.test";
        if (without != "Session:SigningKey") settings["Session:SigningKey"] = Convert.ToBase64String(new byte[32]);
        return settings;
    }
}
