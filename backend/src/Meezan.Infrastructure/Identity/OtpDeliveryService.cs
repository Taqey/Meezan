using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using System.Net;
using System.Net.Mail;
using System.Text;
using System.Text.Json;

namespace Meezan.Infrastructure.Identity;

public sealed record OtpDeliveryResult(bool Delivered, string Channel, string? DevPreviewCode);

public interface IOtpDeliveryService
{
    Task<OtpDeliveryResult> SendOtpAsync(string channel, string destination, string code, string purposeLabelAr, CancellationToken ct);
}

public sealed class OtpDeliveryService : IOtpDeliveryService
{
    private readonly IConfiguration _config;
    private readonly IHostEnvironment _env;
    private readonly IHttpClientFactory _httpClientFactory;
    private readonly ILogger<OtpDeliveryService> _logger;

    public OtpDeliveryService(
        IConfiguration config,
        IHostEnvironment env,
        IHttpClientFactory httpClientFactory,
        ILogger<OtpDeliveryService> logger)
    {
        _config = config;
        _env = env;
        _httpClientFactory = httpClientFactory;
        _logger = logger;
    }

    public async Task<OtpDeliveryResult> SendOtpAsync(
        string channel,
        string destination,
        string code,
        string purposeLabelAr,
        CancellationToken ct)
    {
        var devPreview = _env.IsDevelopment() ? code : null;

        if (string.Equals(channel, "phone", StringComparison.OrdinalIgnoreCase))
        {
            var webhookUrl = _config["Sms:WebhookUrl"];
            if (string.IsNullOrWhiteSpace(webhookUrl))
            {
                _logger.LogInformation("SMS OTP generated for {Destination} ({Purpose}) — Sms:WebhookUrl not configured.", destination, purposeLabelAr);
                return new OtpDeliveryResult(false, "phone", devPreview);
            }

            try
            {
                var client = _httpClientFactory.CreateClient("Sms");
                var payload = JsonSerializer.Serialize(new
                {
                    to = destination,
                    message = $"رمز التحقق الخاص بك في ميزان ({purposeLabelAr}): {code} — صالح لمدة 10 دقائق."
                });
                using var req = new HttpRequestMessage(HttpMethod.Post, webhookUrl)
                {
                    Content = new StringContent(payload, Encoding.UTF8, "application/json")
                };
                var apiKey = _config["Sms:ApiKey"];
                if (!string.IsNullOrWhiteSpace(apiKey))
                    req.Headers.TryAddWithoutValidation("Authorization", $"Bearer {apiKey}");

                using var resp = await client.SendAsync(req, ct);
                return new OtpDeliveryResult(resp.IsSuccessStatusCode, "phone", devPreview);
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Failed to send SMS OTP to {Destination}", destination);
                return new OtpDeliveryResult(false, "phone", devPreview);
            }
        }

        var smtpHost = _config["Smtp:Host"];
        var smtpFrom = _config["Smtp:From"] ?? _config["Smtp:Username"];
        if (string.IsNullOrWhiteSpace(smtpHost) || string.IsNullOrWhiteSpace(smtpFrom))
        {
            _logger.LogInformation("Email OTP generated for {Destination} ({Purpose}) — Smtp:Host not configured.", destination, purposeLabelAr);
            return new OtpDeliveryResult(false, "email", devPreview);
        }

        try
        {
            var port = int.TryParse(_config["Smtp:Port"], out var p) && p > 0 ? p : 587;
            var username = _config["Smtp:Username"];
            var password = _config["Smtp:Password"];
            var enableSsl = !bool.TryParse(_config["Smtp:EnableSsl"], out var ssl) || ssl;

            using var smtp = new SmtpClient(smtpHost, port)
            {
                EnableSsl = enableSsl,
                DeliveryMethod = SmtpDeliveryMethod.Network
            };
            if (!string.IsNullOrWhiteSpace(username) && !string.IsNullOrWhiteSpace(password))
                smtp.Credentials = new NetworkCredential(username, password);

            using var mail = new MailMessage(smtpFrom, destination)
            {
                Subject = $"ميزان — رمز التحقق ({purposeLabelAr})",
                Body = $"مرحباً،\n\nرمز التحقق الخاص بك في منصة ميزان هو: {code}\nالرمز صالح لمدة 10 دقائق ولا تشاركه مع أي شخص.",
                IsBodyHtml = false
            };

            await smtp.SendMailAsync(mail, ct);
            return new OtpDeliveryResult(true, "email", devPreview);
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Failed to send Email OTP to {Destination}", destination);
            return new OtpDeliveryResult(false, "email", devPreview);
        }
    }
}
