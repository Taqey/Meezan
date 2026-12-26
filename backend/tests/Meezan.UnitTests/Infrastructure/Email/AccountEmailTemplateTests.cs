using System.Globalization;
using System.Net.Mime;
using System.Text;
using Meezan.Application.Features.Auth.Common.Models;
using Meezan.Infrastructure.Email;

namespace Meezan.UnitTests.Infrastructure.Email;

public sealed class AccountEmailTemplateTests
{
    private static readonly SmtpOptions TestOptions = new()
    {
        Host = "smtp.gmail.com",
        Port = 587,
        From = "no-reply@meezan.app",
        ReplyTo = "support@meezan.app",
        EnableSsl = true
    };

    [Theory]
    [InlineData(AccountEmail.Verify, "482910")]
    [InlineData(AccountEmail.Reset, "917304")]
    [InlineData(AccountEmail.Exists, null)]
    public void Creates_multipart_alternative_message_with_utf8_and_anti_spam_headers(AccountEmail kind, string? code)
    {
        using var message = WithCulture("ar-EG", () => AccountEmailTemplate.CreateMessage(TestOptions, kind, "user@example.com", code));

        Assert.Equal("no-reply@meezan.app", message.From?.Address);
        Assert.Equal(AccountEmailTemplate.DefaultDisplayName, message.From?.DisplayName);
        Assert.Single(message.To);
        Assert.Equal("user@example.com", message.To[0].Address);
        Assert.Single(message.ReplyToList);
        Assert.Equal("support@meezan.app", message.ReplyToList[0].Address);

        Assert.Equal(Encoding.UTF8, message.SubjectEncoding);
        Assert.Equal(Encoding.UTF8, message.BodyEncoding);
        Assert.Equal(Encoding.UTF8, message.HeadersEncoding);
        Assert.Equal("auto-generated", message.Headers["Auto-Submitted"]);
        Assert.Equal("All", message.Headers["X-Auto-Response-Suppress"]);
        Assert.False(string.IsNullOrWhiteSpace(message.Subject));

        Assert.Equal(2, message.AlternateViews.Count);
        Assert.Equal(MediaTypeNames.Text.Plain, message.AlternateViews[0].ContentType.MediaType);
        Assert.Equal("utf-8", message.AlternateViews[0].ContentType.CharSet);
        Assert.Equal(MediaTypeNames.Text.Html, message.AlternateViews[1].ContentType.MediaType);
        Assert.Equal("utf-8", message.AlternateViews[1].ContentType.CharSet);
    }

    [Theory]
    [InlineData(AccountEmail.Verify, "123456")]
    [InlineData(AccountEmail.Reset, "654321")]
    public void Renders_arabic_rtl_html_with_brand_colors_and_ltr_isolated_code_box(AccountEmail kind, string code)
    {
        var html = WithCulture("ar-EG", () => AccountEmailTemplate.RenderHtml(kind, code));
        var plain = WithCulture("ar-EG", () => AccountEmailTemplate.RenderPlainText(kind, code));

        Assert.Contains("lang=\"ar\" dir=\"rtl\"", html);
        Assert.Contains("#06281E", html);
        Assert.Contains("#EFF5F1", html);
        Assert.Contains("#10B981", html);
        Assert.Contains("#C4D3CB", html);
        Assert.Contains("direction:ltr;unicode-bidi:isolate;", html);
        Assert.Contains(code, html);
        Assert.Contains("تجاهل", html);
        Assert.Contains("توصية", html);

        Assert.Contains(code, plain);
        Assert.Contains("ميزان", plain);
    }

    [Theory]
    [InlineData(AccountEmail.Verify, "246810")]
    [InlineData(AccountEmail.Reset, "135790")]
    public void Renders_english_ltr_html_and_plain_text_for_code_emails(AccountEmail kind, string code)
    {
        var html = WithCulture("en-US", () => AccountEmailTemplate.RenderHtml(kind, code));
        var plain = WithCulture("en-US", () => AccountEmailTemplate.RenderPlainText(kind, code));

        Assert.Contains("lang=\"en\" dir=\"ltr\"", html);
        Assert.Contains(code, html);
        Assert.Contains("Verification Code", html);
        Assert.Contains("not licensed investment advice", html);

        Assert.Contains(code, plain);
        Assert.Contains("Meezan", plain);
    }

    [Fact]
    public void Exists_email_omits_code_box_in_both_languages()
    {
        var htmlAr = WithCulture("ar-EG", () => AccountEmailTemplate.RenderHtml(AccountEmail.Exists));
        var htmlEn = WithCulture("en-US", () => AccountEmailTemplate.RenderHtml(AccountEmail.Exists));

        Assert.DoesNotContain("كود التحقق", htmlAr);
        Assert.DoesNotContain("Verification Code", htmlEn);
        Assert.Contains("حساب فعلاً", htmlAr);
        Assert.Contains("already have an account", htmlEn);
    }

    [Fact]
    public void Encodes_html_special_characters_in_code()
    {
        var html = WithCulture("en-US", () => AccountEmailTemplate.RenderHtml(AccountEmail.Verify, "<script>123</script>"));

        Assert.DoesNotContain("<script>123</script>", html);
        Assert.Contains("&lt;script&gt;123&lt;/script&gt;", html);
    }

    private static T WithCulture<T>(string cultureName, Func<T> action)
    {
        var previous = CultureInfo.CurrentUICulture;
        try
        {
            CultureInfo.CurrentUICulture = new CultureInfo(cultureName);
            return action();
        }
        finally
        {
            CultureInfo.CurrentUICulture = previous;
        }
    }
}
