using System.Globalization;
using System.Net;
using System.Net.Mail;
using System.Net.Mime;
using System.Text;
using Meezan.Application.Common.Text;
using Meezan.Application.Features.Auth.Common.Models;

namespace Meezan.Infrastructure.Email;

/// <summary>Builds multipart/alternative (plain text + branded HTML) account emails for Meezan.</summary>
public static class AccountEmailTemplate
{
    public const string DefaultDisplayName = "ميزان | Meezan";

    public static string GetSubject(AccountEmail email) => Messages.Get($"Mail_{email}_Subject");

    public static MailMessage CreateMessage(SmtpOptions options, AccountEmail email, string to, string? code = null)
    {
        var displayName = string.IsNullOrWhiteSpace(options.FromName) ? DefaultDisplayName : options.FromName;
        var message = new MailMessage
        {
            From = new MailAddress(options.From, displayName, Encoding.UTF8),
            Subject = GetSubject(email),
            SubjectEncoding = Encoding.UTF8,
            BodyEncoding = Encoding.UTF8,
            HeadersEncoding = Encoding.UTF8,
            IsBodyHtml = false
        };

        message.To.Add(new MailAddress(to));
        if (!string.IsNullOrWhiteSpace(options.ReplyTo))
            message.ReplyToList.Add(new MailAddress(options.ReplyTo));

        message.Headers.Add("Auto-Submitted", "auto-generated");
        message.Headers.Add("X-Auto-Response-Suppress", "All");

        var plainView = AlternateView.CreateAlternateViewFromString(
            RenderPlainText(email, code),
            Encoding.UTF8,
            MediaTypeNames.Text.Plain);
        plainView.TransferEncoding = TransferEncoding.QuotedPrintable;

        var htmlView = AlternateView.CreateAlternateViewFromString(
            RenderHtml(email, code),
            Encoding.UTF8,
            MediaTypeNames.Text.Html);
        htmlView.TransferEncoding = TransferEncoding.QuotedPrintable;

        message.AlternateViews.Add(plainView);
        message.AlternateViews.Add(htmlView);

        return message;
    }

    public static string RenderPlainText(AccountEmail email, string? code = null)
    {
        var english = IsEnglish();
        var subject = GetSubject(email);
        var body = FormatBody(email, code);
        var brand = english ? "Meezan" : "ميزان (Meezan)";
        var security = SecurityNote(email, english);
        var disclaimer = english
            ? "Meezan is a financial analysis and planning tool, not licensed investment advice or a buy/sell recommendation."
            : "ميزان أداة تحليل وتخطيط مالي، وليس توصية بشراء أو بيع أو استشارة استثمارية مرخصة.";

        var sb = new StringBuilder();
        sb.AppendLine(brand);
        sb.AppendLine(new string('=', 32));
        sb.AppendLine();
        sb.AppendLine(subject);
        sb.AppendLine();
        sb.AppendLine(body);
        if (!string.IsNullOrWhiteSpace(security))
        {
            sb.AppendLine();
            sb.AppendLine(security);
        }
        sb.AppendLine();
        sb.AppendLine(new string('-', 32));
        sb.AppendLine(disclaimer);
        return sb.ToString();
    }

    public static string RenderHtml(AccountEmail email, string? code = null)
    {
        var english = IsEnglish();
        var lang = english ? "en" : "ar";
        var dir = english ? "ltr" : "rtl";
        var align = english ? "left" : "right";
        var brandTitle = english ? "Meezan" : "ميزان";
        var brandSubtitle = english ? "Personal Financial Assistant" : "مساعدك المالي الشخصي";
        var subject = WebUtility.HtmlEncode(GetSubject(email));
        var hasCode = !string.IsNullOrWhiteSpace(code);
        var encodedCode = hasCode ? WebUtility.HtmlEncode(code!.Trim()) : string.Empty;
        var bodyHtml = BuildBodyParagraphs(email, code, hasCode);
        var codeLabel = english ? "Verification Code" : "كود التحقق";
        var codeHint = english ? "Valid for a few minutes — do not share this code with anyone." : "صالح لدقائق قليلة — لا تشارك هذا الكود مع أي شخص.";
        var securityNote = WebUtility.HtmlEncode(SecurityNote(email, english));
        var disclaimer = english
            ? "Meezan is a financial analysis and planning tool, not licensed investment advice or a buy/sell recommendation."
            : "ميزان أداة تحليل وتخطيط مالي، وليس توصية بشراء أو بيع أو استشارة استثمارية مرخصة.";
        var preheader = hasCode
            ? WebUtility.HtmlEncode(english ? $"Your Meezan code: {code}" : $"كود ميزان الخاص بك: {code}")
            : subject;

        var codeBlock = hasCode
            ? $"""
                                        <tr>
                                          <td style="padding:20px 0 24px 0;">
                                            <table role="presentation" width="100%" cellpadding="0" cellspacing="0" border="0" style="background-color:#EFF5F1;border:2px solid #10B981;border-radius:12px;">
                                              <tr>
                                                <td align="center" style="padding:18px 20px 6px 20px;font-family:'IBM Plex Sans Arabic','Segoe UI',Tahoma,Arial,sans-serif;font-size:13px;font-weight:600;color:#0A6B4C;">
                                                  {codeLabel}
                                                </td>
                                              </tr>
                                              <tr>
                                                <td align="center" dir="ltr" style="padding:4px 20px 14px 20px;direction:ltr;unicode-bidi:isolate;font-family:'Courier New',Consolas,Monaco,monospace;font-size:34px;font-weight:700;letter-spacing:8px;color:#06150F;line-height:1.2;">
                                                  {encodedCode}
                                                </td>
                                              </tr>
                                              <tr>
                                                <td align="center" style="padding:0 20px 16px 20px;font-family:'IBM Plex Sans Arabic','Segoe UI',Tahoma,Arial,sans-serif;font-size:12px;color:#43534B;">
                                                  {codeHint}
                                                </td>
                                              </tr>
                                            </table>
                                          </td>
                                        </tr>
               """
            : string.Empty;

        return $"""
                <!DOCTYPE html>
                <html lang="{lang}" dir="{dir}">
                <head>
                  <meta charset="utf-8" />
                  <meta name="viewport" content="width=device-width,initial-scale=1" />
                  <meta name="color-scheme" content="light" />
                  <title>{subject}</title>
                </head>
                <body style="margin:0;padding:0;background-color:#EFF5F1;color:#06150F;font-family:'IBM Plex Sans Arabic','Segoe UI',Tahoma,Arial,sans-serif;-webkit-text-size-adjust:100%;">
                  <div style="display:none;max-height:0;overflow:hidden;opacity:0;mso-hide:all;">{preheader}</div>
                  <table role="presentation" width="100%" cellpadding="0" cellspacing="0" border="0" style="background-color:#EFF5F1;padding:32px 16px;">
                    <tr>
                      <td align="center">
                        <table role="presentation" width="560" cellpadding="0" cellspacing="0" border="0" style="max-width:560px;width:100%;background-color:#FFFFFF;border:1px solid #C4D3CB;border-radius:16px;overflow:hidden;">
                          <tr>
                            <td style="background-color:#06281E;padding:24px 28px;border-bottom:4px solid #10B981;">
                              <table role="presentation" width="100%" cellpadding="0" cellspacing="0" border="0">
                                <tr>
                                  <td align="{align}" valign="middle">
                                    <table role="presentation" cellpadding="0" cellspacing="0" border="0">
                                      <tr>
                                        <td valign="middle" style="padding-{(english ? "right" : "left")}:12px;">
                                          <svg width="34" height="25" viewBox="0 0 175 127" xmlns="http://www.w3.org/2000/svg" role="img" aria-label="Meezan">
                                            <path fill="#10B981" d="M55 0H92V44L52 106H0V83Z" />
                                            <path fill="#10B981" d="M123 21H175V44L120 127H83V83Z" />
                                          </svg>
                                        </td>
                                        <td valign="middle" style="font-family:Alexandria,'IBM Plex Sans Arabic','Segoe UI',Tahoma,Arial,sans-serif;">
                                          <div style="font-size:22px;font-weight:700;color:#FFFFFF;line-height:1.2;">{brandTitle}</div>
                                          <div style="font-size:12px;font-weight:500;color:#B9D9CD;line-height:1.4;">{brandSubtitle}</div>
                                        </td>
                                      </tr>
                                    </table>
                                  </td>
                                </tr>
                              </table>
                            </td>
                          </tr>
                          <tr>
                            <td align="{align}" style="padding:30px 28px 20px 28px;">
                              <table role="presentation" width="100%" cellpadding="0" cellspacing="0" border="0">
                                <tr>
                                  <td align="{align}" style="font-family:Alexandria,'IBM Plex Sans Arabic','Segoe UI',Tahoma,Arial,sans-serif;font-size:22px;font-weight:700;color:#06150F;line-height:1.4;padding-bottom:14px;">
                                    {subject}
                                  </td>
                                </tr>
                                <tr>
                                  <td align="{align}" style="font-family:'IBM Plex Sans Arabic','Segoe UI',Tahoma,Arial,sans-serif;font-size:15px;line-height:1.75;color:#1F2D27;">
                                    {bodyHtml}
                                  </td>
                                </tr>
                {codeBlock}
                                <tr>
                                  <td align="{align}" style="padding:14px 16px;background-color:#F8FAF9;border-radius:10px;border:1px solid #E3ECE7;font-family:'IBM Plex Sans Arabic','Segoe UI',Tahoma,Arial,sans-serif;font-size:13px;line-height:1.65;color:#43534B;">
                                    {securityNote}
                                  </td>
                                </tr>
                              </table>
                            </td>
                          </tr>
                          <tr>
                            <td align="{align}" style="padding:18px 28px 24px 28px;background-color:#F8FAF9;border-top:1px solid #E3ECE7;font-family:'IBM Plex Sans Arabic','Segoe UI',Tahoma,Arial,sans-serif;font-size:12px;line-height:1.65;color:#576860;">
                              <div style="margin-bottom:6px;">{disclaimer}</div>
                              <div style="color:#7A8C84;">&copy; {DateTime.UtcNow.Year} {brandTitle} (Meezan)</div>
                            </td>
                          </tr>
                        </table>
                      </td>
                    </tr>
                  </table>
                </body>
                </html>
                """;
    }

    private static bool IsEnglish() =>
        CultureInfo.CurrentUICulture.TwoLetterISOLanguageName.Equals("en", StringComparison.OrdinalIgnoreCase);

    private static string FormatBody(AccountEmail email, string? code)
    {
        var template = Messages.Get($"Mail_{email}_Body");
        return string.IsNullOrWhiteSpace(code) ? template : string.Format(CultureInfo.InvariantCulture, template, code);
    }

    private static string BuildBodyParagraphs(AccountEmail email, string? code, bool hasCode)
    {
        var formatted = FormatBody(email, code);
        var lines = formatted
            .Split(['\r', '\n'], StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

        var sb = new StringBuilder();
        foreach (var line in lines)
        {
            // When rendering a dedicated code box, omit the raw "Your code: XXXX" line from the prose if it only duplicates the code box.
            if (hasCode && line.Contains(code!, StringComparison.Ordinal) && line.Length <= code!.Length + 24)
                continue;

            sb.Append("<p style=\"margin:0 0 10px 0;\">")
              .Append(WebUtility.HtmlEncode(line))
              .Append("</p>");
        }

        if (sb.Length == 0)
        {
            var fallback = IsEnglish()
                ? "Use the code below to complete your request in Meezan."
                : "استخدم الكود التالي لإتمام طلبك في تطبيق ميزان.";
            sb.Append("<p style=\"margin:0 0 10px 0;\">").Append(fallback).Append("</p>");
        }

        return sb.ToString();
    }

    private static string SecurityNote(AccountEmail email, bool english) => email switch
    {
        AccountEmail.Reset => english
            ? "Didn't request a password reset? Ignore this message — your password has not changed."
            : "لم تطلب تغيير كلمة السر؟ تجاهل هذه الرسالة بأمان — كلمة السر الخاصة بك لم تتغير.",
        AccountEmail.Exists => english
            ? "If this wasn't you, no action is needed — your account remains protected."
            : "إذا لم تكن أنت من حاول التسجيل، فلا يلزم اتخاذ أي إجراء — حسابك محمي.",
        _ => english
            ? "Didn't request this code? Ignore this message — no account will be activated without it."
            : "لم تطلب هذا الكود؟ تجاهل الرسالة بأمان — لن يتم تفعيل أي حساب بدونه."
    };
}
