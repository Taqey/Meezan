namespace Meezan.Application.Features.Auth.Common.Models;

/// <param name="Subject">Google's own id for the person. The email can change, this cannot.</param>
/// <param name="OwnsEmail">Google runs this mailbox (Gmail or Workspace), so it can vouch for who owns it.</param>
public sealed record GoogleProfile(string Subject, string Email, bool OwnsEmail);
