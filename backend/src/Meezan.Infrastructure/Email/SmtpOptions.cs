namespace Meezan.Infrastructure.Email;

/// <summary>The <c>Smtp</c> section, the same one the old API reads.</summary>
public sealed class SmtpOptions
{
    public const string SectionName = "Smtp";

    public string Host { get; set; } = string.Empty;
    public int Port { get; set; } = 587;
    public string From { get; set; } = string.Empty;
    public string FromName { get; set; } = AccountEmailTemplate.DefaultDisplayName;
    public string? ReplyTo { get; set; }
    public string? Username { get; set; }
    public string? Password { get; set; }
    public bool EnableSsl { get; set; } = true;
}
